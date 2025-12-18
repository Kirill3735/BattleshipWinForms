using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace BattleshipWinForms.Game
{
    public enum CellState { Empty, Ship, Hit, Miss, Sunk }
    public enum ShotOutcome { Miss, Hit, Sunk, Win }

    public sealed class Ship
    {
        public List<Point> Cells { get; private set; }
        private readonly HashSet<Tuple<int, int>> _hits = new HashSet<Tuple<int, int>>();

        public Ship(IEnumerable<Point> cells)
        {
            Cells = cells.ToList();
        }

        public bool Contains(Point p)
        {
            for (int i = 0; i < Cells.Count; i++)
            {
                var c = Cells[i];
                if (c.X == p.X && c.Y == p.Y) return true;
            }
            return false;
        }

        public bool Hit(Point p)
        {
            _hits.Add(Tuple.Create(p.X, p.Y));
            return IsSunk;
        }

        public bool IsSunk { get { return _hits.Count >= Cells.Count; } }

        public IEnumerable<Point> AllCells() { return Cells; }
    }

    public sealed class Board
    {
        public const int Size = 10;
        public CellState[,] Cells { get; private set; }
        public List<Ship> Ships { get; private set; }

        public static readonly int[] Fleet = new int[] { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };

        public Board()
        {
            Cells = new CellState[Size, Size];
            Ships = new List<Ship>();
        }

        public void Reset()
        {
            Array.Clear(Cells, 0, Cells.Length);
            Ships.Clear();
        }

        public void AutoPlace(Random rng)
        {
            Reset();
            for (int fi = 0; fi < Fleet.Length; fi++)
            {
                int len = Fleet[fi];
                bool placed = false;
                for (int tries = 0; tries < 1000 && !placed; tries++)
                {
                    bool horiz = rng.Next(2) == 0;
                    int x = rng.Next(horiz ? Size - len + 1 : Size);
                    int y = rng.Next(horiz ? Size : Size - len + 1);
                    List<Point> cells = new List<Point>();
                    for (int i = 0; i < len; i++)
                        cells.Add(new Point(x + (horiz ? i : 0), y + (horiz ? 0 : i)));
                    if (CanPlace(cells))
                    {
                        PlaceShip(cells);
                        placed = true;
                    }
                }
                if (!placed) throw new InvalidOperationException("Не удалось расставить корабли");
            }
        }

        public bool TryPlaceShip(int x, int y, int len, bool horiz)
        {
            List<Point> cells = new List<Point>();
            for (int i = 0; i < len; i++)
            {
                int cx = x + (horiz ? i : 0);
                int cy = y + (horiz ? 0 : i);
                cells.Add(new Point(cx, cy));
            }
            if (!CanPlace(cells)) return false;
            PlaceShip(cells);
            return true;
        }

        public Ship GetShipAt(Point p)
        {
            for (int i = 0; i < Ships.Count; i++)
            {
                if (Ships[i].Contains(p)) return Ships[i];
            }
            return null;
        }

        public int GetShipLengthAt(Point p)
        {
            Ship s = GetShipAt(p);
            return s == null ? 0 : s.Cells.Count;
        }

        public void RemoveShip(Ship ship)
        {
            if (ship == null) return;
            for (int i = 0; i < ship.Cells.Count; i++)
            {
                Point c = ship.Cells[i];
                Cells[c.X, c.Y] = CellState.Empty;
            }
            Ships.Remove(ship);
        }

        private bool CanPlace(IEnumerable<Point> cells)
        {
            foreach (var p in cells)
            {
                if (p.X < 0 || p.Y < 0 || p.X >= Size || p.Y >= Size) return false;
                if (Cells[p.X, p.Y] != CellState.Empty) return false;
                foreach (var n in Neighbours(p))
                {
                    if (n.X >= 0 && n.Y >= 0 && n.X < Size && n.Y < Size)
                    {
                        if (Cells[n.X, n.Y] == CellState.Ship) return false;
                    }
                }
            }
            return true;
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

        private void PlaceShip(IEnumerable<Point> cells)
        {
            Ship ship = new Ship(cells);
            Ships.Add(ship);
            foreach (var p in cells)
                Cells[p.X, p.Y] = CellState.Ship;
        }

        public ShotOutcome Shot(Point p, out Ship hitShip)
        {
            hitShip = null;
            var state = Cells[p.X, p.Y];
            if (state == CellState.Hit || state == CellState.Miss || state == CellState.Sunk)
                return ShotOutcome.Miss;

            if (state == CellState.Ship)
            {
                Cells[p.X, p.Y] = CellState.Hit;
                Ship ship = null;
                for (int i = 0; i < Ships.Count; i++)
                {
                    if (Ships[i].Contains(p)) { ship = Ships[i]; break; }
                }
                hitShip = ship;
                bool sunk = ship.Hit(p);
                if (sunk)
                {
                    foreach (var c in ship.AllCells())
                        Cells[c.X, c.Y] = CellState.Sunk;

                    MarkAroundShipAsMiss(ship);

                    bool allSunk = true;
                    for (int i = 0; i < Ships.Count; i++)
                        if (!Ships[i].IsSunk) { allSunk = false; break; }

                    if (allSunk) return ShotOutcome.Win;
                    return ShotOutcome.Sunk;
                }
                return ShotOutcome.Hit;
            }
            else
            {
                Cells[p.X, p.Y] = CellState.Miss;
                return ShotOutcome.Miss;
            }
        }

        private void MarkAroundShipAsMiss(Ship ship)
        {
            foreach (var cell in ship.AllCells())
            {
                foreach (var n in Neighbours(cell))
                {
                    if (n.X < 0 || n.Y < 0 || n.X >= Size || n.Y >= Size) continue;
                    var st = Cells[n.X, n.Y];
                    if (st == CellState.Empty) Cells[n.X, n.Y] = CellState.Miss;
                }
            }
        }
    }
}