using BattleshipWinForms.Game;
using BattleshipWinForms.Net;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BattleshipWinForms
{
    public partial class MainForm : Form
    {
        private enum GamePhase { Placement, Battle }

        private readonly Board myBoard = new Board();
        private readonly Board enemyBoardView = new Board();
        private readonly Random rng = new Random();

        private NetPeer net;
        private bool myTurn = false;
        private bool iAmReady = false;
        private bool enemyReady = false;
        private bool gameOver = false;
        private Point? _lastShot = null;

        // Placement state
        private GamePhase phase = GamePhase.Placement;
        private bool placeHorizontal = true;
        private Dictionary<int, int> remain = new Dictionary<int, int>(); // len -> count

        public MainForm()
        {
            InitializeComponent();
            SetupGrid(this.gridOwn, true);
            SetupGrid(this.gridEnemy, false);

            this.btnHost.Click += async delegate { await OnHostAsync(); };
            this.btnJoin.Click += async delegate { await OnJoinAsync(); };
            this.btnDisconnect.Click += delegate { Disconnect(); };
            this.btnRematch.Click += async delegate { await RequestRematchAsync(); };

            this.gridEnemy.CellClick += GridEnemy_CellClick;
            this.gridOwn.CellMouseUp += GridOwn_CellMouseUp;

            this.btnRotate.Click += delegate { placeHorizontal = !placeHorizontal; UpdateStatus(placeHorizontal ? "Ориентация: горизонтально" : "Ориентация: вертикально"); };
            this.btnAuto.Click += delegate { AutoPlaceAndLockRemain(); };
            this.btnClear.Click += delegate { EnterPlacementMode(true); }; // полное восстановление пула
            this.btnReady.Click += async delegate { await OnReadyAsync(); };
            this.cmbLen.SelectedIndexChanged += delegate { };

            EnterPlacementMode(true); // первый запуск: полный пул
            UpdateStatus("Оффлайн. Выберите Host или Join.");
        }

        private void SetupGrid(DataGridView grid, bool isOwn)
        {
            grid.RowHeadersVisible = false;
            grid.ColumnHeadersVisible = false;
            grid.AllowUserToResizeColumns = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.ScrollBars = ScrollBars.None;
            grid.Width = 400; grid.Height = 400;
            grid.RowTemplate.Height = 40;

            grid.Columns.Clear();
            for (int i = 0; i < Board.Size; i++)
            {
                var col = new DataGridViewTextBoxColumn();
                col.Width = 40;
                grid.Columns.Add(col);
            }
            grid.Rows.Clear();
            for (int y = 0; y < Board.Size; y++)
            {
                grid.Rows.Add();
                grid.Rows[y].Height = 40;
            }

            grid.CellPainting += (s, e) =>
            {
                e.Handled = true;
                e.PaintBackground(e.ClipBounds, true);

                var board = isOwn ? myBoard : enemyBoardView;
                var st = board.Cells[e.ColumnIndex, e.RowIndex];
                var rect = e.CellBounds;

                using (var pen = new System.Drawing.Pen(Color.Gray))
                {
                    e.Graphics.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
                }

                if (isOwn)
                {
                    if (st == CellState.Ship) Fill(e, Color.LightGray);
                    if (st == CellState.Hit || st == CellState.Sunk) DrawX(e, Color.DarkRed);
                    if (st == CellState.Miss) DrawDot(e, Color.DimGray);
                }
                else
                {
                    if (st == CellState.Hit || st == CellState.Sunk) DrawX(e, Color.Red);
                    if (st == CellState.Miss) DrawDot(e, Color.DarkGray);
                }
            };
        }

        private static void Fill(DataGridViewCellPaintingEventArgs e, Color c)
        {
            using (var br = new SolidBrush(c))
            {
                var r = e.CellBounds; r.Inflate(-1, -1);
                e.Graphics.FillRectangle(br, r);
            }
        }
        private static void DrawX(DataGridViewCellPaintingEventArgs e, Color c)
        {
            using (var pen = new Pen(c, 3))
            {
                var r = e.CellBounds; r.Inflate(-6, -6);
                e.Graphics.DrawLine(pen, r.Left, r.Top, r.Right, r.Bottom);
                e.Graphics.DrawLine(pen, r.Right, r.Top, r.Left, r.Bottom);
            }
        }
        private static void DrawDot(DataGridViewCellPaintingEventArgs e, Color c)
        {
            using (var br = new SolidBrush(c))
            {
                var r = e.CellBounds;
                var cx = r.Left + r.Width / 2;
                var cy = r.Top + r.Height / 2;
                e.Graphics.FillEllipse(br, cx - 4, cy - 4, 8, 8);
            }
        }

        // === Placement helpers ===
        private void EnterPlacementMode(bool resetRemain)
        {
            phase = GamePhase.Placement;
            gameOver = false;
            iAmReady = false;

            if (resetRemain)
            {
                remain.Clear();
                remain[4] = 1;
                remain[3] = 2;
                remain[2] = 3;
                remain[1] = 4;
                placeHorizontal = true;
                if (this.cmbLen.Items.Count > 0) this.cmbLen.SelectedIndex = 0;
            }

            myBoard.Reset();
            enemyBoardView.Reset();
            RedrawBoards();
            UpdateRemainLabel();
            SetPlacementControlsEnabled(true);
            UpdateStatus("Режим размещения: ЛКМ — поставить, ПКМ по палубе — удалить. Нажмите 'Готов'.");
        }

        private void AutoPlaceAndLockRemain()
        {
            myBoard.AutoPlace(rng);
            remain[4] = 0; remain[3] = 0; remain[2] = 0; remain[1] = 0;
            RedrawBoards();
            UpdateRemainLabel();
            // Разрешаем 'Готов' только если есть соединение
            this.btnReady.Enabled = (net != null && net.IsConnected);
        }

        private void SetPlacementControlsEnabled(bool enabled)
        {
            // why: блокировать/разблокировать управление размещением целиком
            if (this.cmbLen != null) this.cmbLen.Enabled = enabled;
            if (this.btnRotate != null) this.btnRotate.Enabled = enabled;
            if (this.btnAuto != null) this.btnAuto.Enabled = enabled;
            if (this.btnClear != null) this.btnClear.Enabled = enabled;
            if (this.btnReady != null)
                this.btnReady.Enabled = enabled && (net != null && net.IsConnected) && IsFleetComplete();
        }

        private void GridOwn_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (phase != GamePhase.Placement) return;

            if (e.Button == MouseButtons.Left)
            {
                int x = e.ColumnIndex, y = e.RowIndex;
                int len = SelectedLength();
                if (remain.ContainsKey(len) && remain[len] > 0)
                {
                    bool ok = myBoard.TryPlaceShip(x, y, len, placeHorizontal);
                    if (ok)
                    {
                        remain[len] = remain[len] - 1;
                        RedrawBoards();
                        UpdateRemainLabel();
                        this.btnReady.Enabled = (net != null && net.IsConnected) && IsFleetComplete();
                    }
                    else
                    {
                        UpdateStatus("Нельзя установить здесь корабль — пересечение/выход/соседство.");
                    }
                }
                else
                {
                    UpdateStatus("Все корабли такой длины уже размещены.");
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                Point p = new Point(e.ColumnIndex, e.RowIndex);
                int lenAt = myBoard.GetShipLengthAt(p);
                if (lenAt > 0)
                {
                    Ship s = myBoard.GetShipAt(p);
                    myBoard.RemoveShip(s);
                    remain[lenAt] = remain[lenAt] + 1;     // <- пул пополняется
                    RedrawBoards();
                    UpdateRemainLabel();
                    this.btnReady.Enabled = false;         // флот неполный
                }
                else
                {
                    placeHorizontal = !placeHorizontal;
                    UpdateStatus(placeHorizontal ? "Ориентация: горизонтально" : "Ориентация: вертикально");
                }
            }
        }

        private int SelectedLength()
        {
            int idx = this.cmbLen.SelectedIndex;
            if (idx == 0) return 4;
            if (idx == 1) return 3;
            if (idx == 2) return 2;
            return 1;
        }

        private void UpdateRemainLabel()
        {
            int r4 = remain.ContainsKey(4) ? remain[4] : 0;
            int r3 = remain.ContainsKey(3) ? remain[3] : 0;
            int r2 = remain.ContainsKey(2) ? remain[2] : 0;
            int r1 = remain.ContainsKey(1) ? remain[1] : 0;
            this.lblRemain.Text = string.Format("Осталось:\n4-пал: {0}\n3-пал: {1}\n2-пал: {2}\n1-пал: {3}", r4, r3, r2, r1);
        }

        private bool IsFleetComplete()
        {
            return remain[4] == 0 && remain[3] == 0 && remain[2] == 0 && remain[1] == 0;
        }

        private async Task OnReadyAsync()
        {
            if (phase != GamePhase.Placement) return;
            if (!IsFleetComplete())
            {
                UpdateStatus("Расставьте все корабли перед 'Готов'.");
                return;
            }
            if (net == null || !net.IsConnected)
            {
                UpdateStatus("Нет соединения. Сначала Host/Join.");
                return;
            }
            iAmReady = true;
            await net.SendAsync("READY");
            UpdateStatus("Готов. Ждём соперника...");
            TryEnterBattleIfBothReady();
        }

        private void TryEnterBattleIfBothReady()
        {
            if (iAmReady && enemyReady)
            {
                phase = GamePhase.Battle;
                myTurn = (net != null && net.IsHost);
                gameOver = false;
                _lastShot = null;
                SetPlacementControlsEnabled(false); // <- блокируем кнопки размещения при старте боя
                UpdateStatus(myTurn ? "Ваш ход." : "Ход соперника.");
            }
        }

        // === Connect / Net ===
        private async Task OnHostAsync()
        {
            try
            {
                if (net != null) net.Dispose();
                net = new NetPeer();
                SubscribeNet(net);
                ToggleUiConnected(true);
                await net.HostAsync((int)numPort.Value);
                EnterPlacementMode(true);
                UpdateStatus("Host: разместите флот и нажмите 'Готов'.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Host error");
                ToggleUiConnected(false);
            }
        }

        private async Task OnJoinAsync()
        {
            try
            {
                if (net != null) net.Dispose();
                net = new NetPeer();
                SubscribeNet(net);
                ToggleUiConnected(true);
                await net.JoinAsync(txtIp.Text.Trim(), (int)numPort.Value);
                EnterPlacementMode(true);
                UpdateStatus("Client: разместите флот и нажмите 'Готов'. Ходит Host.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Join error");
                ToggleUiConnected(false);
            }
        }

        private void SubscribeNet(NetPeer p)
        {
            p.LineReceived += delegate (string line) { BeginInvoke(new Action(delegate { OnLine(line); })); };
            p.Disconnected += delegate (string reason)
            {
                BeginInvoke(new Action(delegate
                {
                    UpdateStatus("Отключено: " + reason);
                    ToggleUiConnected(false);
                    EnterPlacementMode(true); // возврат к чистой расстановке
                }));
            };
        }

        private void ToggleUiConnected(bool connected)
        {
            btnHost.Enabled = !connected;
            btnJoin.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            btnRematch.Enabled = connected;
            // Контролы размещения активны только в фазе Placement
            SetPlacementControlsEnabled(connected && phase == GamePhase.Placement);
        }

        private async void OnLine(string line)
        {
            if (line.StartsWith("HELLO")) return;

            if (line == "READY")
            {
                enemyReady = true;
                TryEnterBattleIfBothReady();
                return;
            }

            if (line.StartsWith("SHOT "))
            {
                if (gameOver || phase != GamePhase.Battle) return;
                var parts = line.Split(' ');
                int x = int.Parse(parts[1]);
                int y = int.Parse(parts[2]);

                Ship hitShip;
                var outcome = myBoard.Shot(new Point(x, y), out hitShip);
                RedrawBoards();

                switch (outcome)
                {
                    case ShotOutcome.Miss:
                        if (net != null) await net.SendAsync("RESULT miss");
                        myTurn = true;
                        UpdateStatus("Промах соперника. Ваш ход.");
                        break;

                    case ShotOutcome.Hit:
                        if (net != null) await net.SendAsync("RESULT hit");
                        myTurn = false;
                        UpdateStatus("Попадание соперника. Его ход продолжится.");
                        break;

                    case ShotOutcome.Sunk:
                        if (net != null) await net.SendAsync("RESULT sunk " + SerializeShipCells(hitShip));
                        myTurn = false;
                        UpdateStatus("Корабль потоплен соперником.");
                        break;

                    case ShotOutcome.Win:
                        if (net != null) await net.SendAsync("RESULT lose " + SerializeShipCells(hitShip));
                        gameOver = true;
                        UpdateStatus("Вы проиграли. Предложите переиграть.");
                        var resLose = MessageBox.Show("Вы проиграли. Переиграть?", "Игра окончена", MessageBoxButtons.YesNo);
                        if (resLose == DialogResult.Yes) await RequestRematchAsync();
                        break;
                }
                return;
            }

            if (line.StartsWith("RESULT "))
            {
                if (gameOver || phase != GamePhase.Battle) return;

                if (line == "RESULT miss")
                {
                    MarkEnemyMiss();
                    myTurn = false;
                    UpdateStatus("Промах. Ход соперника.");
                }
                else if (line == "RESULT hit")
                {
                    MarkEnemyHit(false);
                    myTurn = true;
                    UpdateStatus("Попадание! Стреляйте снова.");
                }
                else if (line.StartsWith("RESULT sunk"))
                {
                    var coords = ExtractCoordsAfterKeyword(line, "RESULT sunk");
                    if (coords != null && coords.Count > 0)
                        MarkEnemySunk(coords);
                    else
                        MarkEnemyHit(true);
                    myTurn = true;
                    UpdateStatus("Корабль потоплен! Ваш ход продолжается.");
                }
                else if (line.StartsWith("RESULT lose"))
                {
                    var coords = ExtractCoordsAfterKeyword(line, "RESULT lose");
                    if (coords != null && coords.Count > 0)
                        MarkEnemySunk(coords);
                    else
                        MarkEnemyHit(true);

                    gameOver = true;
                    UpdateStatus("Вы победили!");
                    var resWin = MessageBox.Show("Вы победили! Переиграть?", "Игра окончена", MessageBoxButtons.YesNo);
                    if (resWin == DialogResult.Yes) await RequestRematchAsync();
                }

                RedrawBoards();
                return;
            }

            if (line == "REMATCH_REQUEST")
            {
                var res = MessageBox.Show("Соперник предлагает переиграть. Согласны?", "Переиграть?", MessageBoxButtons.YesNo);
                if (res == DialogResult.Yes)
                {
                    if (net != null) await net.SendAsync("REMATCH_ACCEPT");
                    StartRematch();
                }
                else
                {
                    if (net != null) await net.SendAsync("REMATCH_DECLINE");
                }
                return;
            }

            if (line == "REMATCH_ACCEPT")
            {
                StartRematch();
                return;
            }

            if (line == "REMATCH_DECLINE")
            {
                MessageBox.Show("Соперник отказался от переигровки.");
                return;
            }
        }

        private string SerializeShipCells(Ship ship)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            bool first = true;
            foreach (var p in ship.AllCells())
            {
                if (!first) sb.Append(';');
                sb.Append(p.X).Append(',').Append(p.Y);
                first = false;
            }
            return sb.ToString();
        }

        private List<Point> ExtractCoordsAfterKeyword(string line, string keyword)
        {
            if (line.Length <= keyword.Length) return new List<Point>();
            string payload = line.Substring(keyword.Length).Trim();
            List<Point> result = new List<Point>();
            if (string.IsNullOrEmpty(payload)) return result;

            string[] parts = payload.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string[] xy = parts[i].Split(',');
                if (xy.Length == 2)
                {
                    int x, y;
                    if (int.TryParse(xy[0], out x) && int.TryParse(xy[1], out y))
                        result.Add(new Point(x, y));
                }
            }
            return result;
        }

        private void MarkEnemySunk(List<Point> shipCells)
        {
            for (int i = 0; i < shipCells.Count; i++)
            {
                var p = shipCells[i];
                enemyBoardView.Cells[p.X, p.Y] = CellState.Sunk;
            }
            for (int i = 0; i < shipCells.Count; i++)
            {
                var p = shipCells[i];
                foreach (var n in Neighbours(p))
                {
                    if (n.X < 0 || n.Y < 0 || n.X >= Board.Size || n.Y >= Board.Size) continue;
                    var st = enemyBoardView.Cells[n.X, n.Y];
                    if (st == CellState.Empty) enemyBoardView.Cells[n.X, n.Y] = CellState.Miss;
                }
            }
        }

        private static IEnumerable<Point> Neighbours(Point p)
        {
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    yield return new Point(p.X + dx, p.Y + dy);
                }
        }

        // === Enemy grid (shooting) ===
        private async void GridEnemy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (phase != GamePhase.Battle) return;
            if (net == null || !net.IsConnected) return;
            if (gameOver) return;
            if (!myTurn) return;

            int x = e.ColumnIndex, y = e.RowIndex;
            var st = enemyBoardView.Cells[x, y];
            if (st == CellState.Miss || st == CellState.Hit || st == CellState.Sunk) return;

            _lastShot = new Point(x, y);
            await net.SendAsync(string.Format("SHOT {0} {1}", x, y));
        }

        private void MarkEnemyMiss()
        {
            if (_lastShot.HasValue)
            {
                Point p = _lastShot.Value;
                enemyBoardView.Cells[p.X, p.Y] = CellState.Miss;
            }
        }

        private void MarkEnemyHit(bool sunk)
        {
            if (_lastShot.HasValue)
            {
                Point p = _lastShot.Value;
                enemyBoardView.Cells[p.X, p.Y] = sunk ? CellState.Sunk : CellState.Hit;
            }
        }

        // === Rematch / misc ===
        private async Task RequestRematchAsync()
        {
            if (net == null || !net.IsConnected) return;
            await net.SendAsync("REMATCH_REQUEST");
        }

        private void StartRematch()
        {
            enemyReady = false;
            iAmReady = false;
            EnterPlacementMode(true); // новый полный пул
            RedrawBoards();
            UpdateStatus("Новая партия: разместите флот и нажмите 'Готов'.");
        }

        private void UpdateStatus(string s) { lblStatus.Text = s; }

        private void RedrawBoards()
        {
            gridOwn.Invalidate();
            gridEnemy.Invalidate();
        }

        private void Disconnect()
        {
            if (net != null) net.Dispose();
            net = null;
            iAmReady = false; enemyReady = false;
            myTurn = false;
            gameOver = false;
            EnterPlacementMode(true);
            ToggleUiConnected(false);
            UpdateStatus("Отключено.");
        }
    }
}