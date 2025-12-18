using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace BattleshipWinForms
{
    public partial class MainForm : Form
    {
        private IContainer components = null;

        private DataGridView gridOwn;
        private DataGridView gridEnemy;
        private Label lblStatus;
        private Button btnHost;
        private Button btnJoin;
        private Button btnDisconnect;
        private Button btnRematch;
        private TextBox txtIp;
        private NumericUpDown numPort;
        private Label lblIp;
        private Label lblPort;
        private Panel topPanel;
        private Panel boardsPanel;

        // Placement UI
        private Panel placementPanel;
        private Label lblPlaceHeader;
        private ComboBox cmbLen;
        private Button btnRotate;
        private Button btnAuto;
        private Button btnClear;
        private Button btnReady;
        private Label lblRemain;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gridOwn = new System.Windows.Forms.DataGridView();
            this.gridEnemy = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnHost = new System.Windows.Forms.Button();
            this.btnJoin = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.btnRematch = new System.Windows.Forms.Button();
            this.txtIp = new System.Windows.Forms.TextBox();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.lblIp = new System.Windows.Forms.Label();
            this.lblPort = new System.Windows.Forms.Label();
            this.topPanel = new System.Windows.Forms.Panel();
            this.boardsPanel = new System.Windows.Forms.Panel();
            this.placementPanel = new System.Windows.Forms.Panel();
            this.lblPlaceHeader = new System.Windows.Forms.Label();
            this.cmbLen = new System.Windows.Forms.ComboBox();
            this.btnRotate = new System.Windows.Forms.Button();
            this.btnAuto = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnReady = new System.Windows.Forms.Button();
            this.lblRemain = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridOwn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridEnemy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.topPanel.SuspendLayout();
            this.boardsPanel.SuspendLayout();
            this.placementPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // gridOwn
            // 
            this.gridOwn.AllowUserToResizeColumns = false;
            this.gridOwn.AllowUserToResizeRows = false;
            this.gridOwn.ColumnHeadersHeight = 29;
            this.gridOwn.ColumnHeadersVisible = false;
            this.gridOwn.Location = new System.Drawing.Point(22, 20);
            this.gridOwn.Name = "gridOwn";
            this.gridOwn.ReadOnly = true;
            this.gridOwn.RowHeadersVisible = false;
            this.gridOwn.RowHeadersWidth = 51;
            this.gridOwn.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.gridOwn.Size = new System.Drawing.Size(400, 400);
            this.gridOwn.TabIndex = 0;
            // 
            // gridEnemy
            // 
            this.gridEnemy.AllowUserToResizeColumns = false;
            this.gridEnemy.AllowUserToResizeRows = false;
            this.gridEnemy.ColumnHeadersHeight = 29;
            this.gridEnemy.ColumnHeadersVisible = false;
            this.gridEnemy.Location = new System.Drawing.Point(520, 20);
            this.gridEnemy.Name = "gridEnemy";
            this.gridEnemy.ReadOnly = true;
            this.gridEnemy.RowHeadersVisible = false;
            this.gridEnemy.RowHeadersWidth = 51;
            this.gridEnemy.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.gridEnemy.Size = new System.Drawing.Size(400, 400);
            this.gridEnemy.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(680, 15);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 16);
            this.lblStatus.TabIndex = 8;
            // 
            // btnHost
            // 
            this.btnHost.Location = new System.Drawing.Point(10, 10);
            this.btnHost.Name = "btnHost";
            this.btnHost.Size = new System.Drawing.Size(70, 28);
            this.btnHost.TabIndex = 0;
            this.btnHost.Text = "Host";
            // 
            // btnJoin
            // 
            this.btnJoin.Location = new System.Drawing.Point(90, 10);
            this.btnJoin.Name = "btnJoin";
            this.btnJoin.Size = new System.Drawing.Size(70, 28);
            this.btnJoin.TabIndex = 1;
            this.btnJoin.Text = "Join";
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.Location = new System.Drawing.Point(170, 10);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(85, 28);
            this.btnDisconnect.TabIndex = 2;
            this.btnDisconnect.Text = "Disconnect";
            // 
            // btnRematch
            // 
            this.btnRematch.Enabled = false;
            this.btnRematch.Location = new System.Drawing.Point(560, 10);
            this.btnRematch.Name = "btnRematch";
            this.btnRematch.Size = new System.Drawing.Size(100, 28);
            this.btnRematch.TabIndex = 7;
            this.btnRematch.Text = "Переиграть";
            // 
            // txtIp
            // 
            this.txtIp.Location = new System.Drawing.Point(295, 12);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new System.Drawing.Size(130, 22);
            this.txtIp.TabIndex = 4;
            this.txtIp.Text = "127.0.0.1";
            // 
            // numPort
            // 
            this.numPort.Location = new System.Drawing.Point(470, 12);
            this.numPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(80, 22);
            this.numPort.TabIndex = 6;
            this.numPort.Value = new decimal(new int[] {
            5555,
            0,
            0,
            0});
            // 
            // lblIp
            // 
            this.lblIp.AutoSize = true;
            this.lblIp.Location = new System.Drawing.Point(270, 15);
            this.lblIp.Name = "lblIp";
            this.lblIp.Size = new System.Drawing.Size(22, 16);
            this.lblIp.TabIndex = 3;
            this.lblIp.Text = "IP:";
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(435, 15);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(34, 16);
            this.lblPort.TabIndex = 5;
            this.lblPort.Text = "Port:";
            // 
            // topPanel
            // 
            this.topPanel.Controls.Add(this.btnHost);
            this.topPanel.Controls.Add(this.btnJoin);
            this.topPanel.Controls.Add(this.btnDisconnect);
            this.topPanel.Controls.Add(this.lblIp);
            this.topPanel.Controls.Add(this.txtIp);
            this.topPanel.Controls.Add(this.lblPort);
            this.topPanel.Controls.Add(this.numPort);
            this.topPanel.Controls.Add(this.btnRematch);
            this.topPanel.Controls.Add(this.lblStatus);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new System.Drawing.Size(1100, 50);
            this.topPanel.TabIndex = 2;
            // 
            // boardsPanel
            // 
            this.boardsPanel.Controls.Add(this.gridOwn);
            this.boardsPanel.Controls.Add(this.gridEnemy);
            this.boardsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boardsPanel.Location = new System.Drawing.Point(160, 50);
            this.boardsPanel.Name = "boardsPanel";
            this.boardsPanel.Size = new System.Drawing.Size(940, 550);
            this.boardsPanel.TabIndex = 0;
            // 
            // placementPanel
            // 
            this.placementPanel.Controls.Add(this.lblPlaceHeader);
            this.placementPanel.Controls.Add(this.cmbLen);
            this.placementPanel.Controls.Add(this.btnRotate);
            this.placementPanel.Controls.Add(this.btnAuto);
            this.placementPanel.Controls.Add(this.btnClear);
            this.placementPanel.Controls.Add(this.btnReady);
            this.placementPanel.Controls.Add(this.lblRemain);
            this.placementPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.placementPanel.Location = new System.Drawing.Point(0, 50);
            this.placementPanel.Name = "placementPanel";
            this.placementPanel.Padding = new System.Windows.Forms.Padding(8);
            this.placementPanel.Size = new System.Drawing.Size(160, 550);
            this.placementPanel.TabIndex = 1;
            // 
            // lblPlaceHeader
            // 
            this.lblPlaceHeader.AutoSize = true;
            this.lblPlaceHeader.Location = new System.Drawing.Point(10, 10);
            this.lblPlaceHeader.Name = "lblPlaceHeader";
            this.lblPlaceHeader.Size = new System.Drawing.Size(90, 16);
            this.lblPlaceHeader.TabIndex = 0;
            this.lblPlaceHeader.Text = "Размещение";
            // 
            // cmbLen
            // 
            this.cmbLen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLen.Items.AddRange(new object[] {
            "Длина: 4",
            "Длина: 3",
            "Длина: 2",
            "Длина: 1"});
            this.cmbLen.Location = new System.Drawing.Point(10, 35);
            this.cmbLen.Name = "cmbLen";
            this.cmbLen.Size = new System.Drawing.Size(130, 24);
            this.cmbLen.TabIndex = 1;
            // 
            // btnRotate
            // 
            this.btnRotate.Location = new System.Drawing.Point(10, 65);
            this.btnRotate.Name = "btnRotate";
            this.btnRotate.Size = new System.Drawing.Size(130, 28);
            this.btnRotate.TabIndex = 2;
            this.btnRotate.Text = "Повернуть";
            // 
            // btnAuto
            // 
            this.btnAuto.Location = new System.Drawing.Point(10, 100);
            this.btnAuto.Name = "btnAuto";
            this.btnAuto.Size = new System.Drawing.Size(130, 28);
            this.btnAuto.TabIndex = 3;
            this.btnAuto.Text = "Случайно";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(10, 135);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(130, 28);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Очистить";
            // 
            // btnReady
            // 
            this.btnReady.Enabled = false;
            this.btnReady.Location = new System.Drawing.Point(10, 170);
            this.btnReady.Name = "btnReady";
            this.btnReady.Size = new System.Drawing.Size(130, 32);
            this.btnReady.TabIndex = 5;
            this.btnReady.Text = "Готов";
            // 
            // lblRemain
            // 
            this.lblRemain.Location = new System.Drawing.Point(10, 210);
            this.lblRemain.Name = "lblRemain";
            this.lblRemain.Size = new System.Drawing.Size(140, 120);
            this.lblRemain.TabIndex = 6;
            this.lblRemain.Text = "Осталось:\n4-пал: 1\n3-пал: 2\n2-пал: 3\n1-пал: 4";
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.boardsPanel);
            this.Controls.Add(this.placementPanel);
            this.Controls.Add(this.topPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Морской бой — WinForms (Host/Client)";
            ((System.ComponentModel.ISupportInitialize)(this.gridOwn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridEnemy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.boardsPanel.ResumeLayout(false);
            this.placementPanel.ResumeLayout(false);
            this.placementPanel.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}