namespace aStar {
    public partial class AStarPathfinding : Form
    {
        const int screenResolution = 1000;
        const int gridResolution = 50;
        const int arrayLen = screenResolution / gridResolution; // should be 20
        Pen blackPen = new Pen(Color.FromArgb(0, 0, 0));
        Color[] colourArray = { Color.White, Color.Black, Color.Blue, Color.Green, Color.Violet, Color.Aquamarine };

        Coordinate startCoords, endCoords;

        bool gridIsConstructed = false;
        bool canEditGrid = true;

        Cell[,] grid = new Cell[arrayLen, arrayLen];

        public void ResetGrid() {
            foreach (Cell c in grid) {
                c.type = CellType.Empty;
                c.fillColourIndex = 0;
            }

            Random rand = new Random();
            Coordinate s, e;
            s.x = rand.Next(arrayLen - 1);
            s.y = rand.Next(arrayLen - 1);
            e.x = s.x;
            e.y = s.y;

            while (e.Equals(s)) {
                e.x = rand.Next(arrayLen - 1); 
                e.y = rand.Next(arrayLen - 1);
            }

            grid[s.x, s.y].fillColourIndex = 2;
            grid[s.x, s.y].type = CellType.Start;
            startCoords.Set(s.x, s.y);

            grid[e.x, e.y].fillColourIndex = 3;
            grid[e.x, e.y].type = CellType.Target;
            endCoords.Set(e.x, e.y);

            gridIsConstructed = true;
            canEditGrid = true;
            Refresh();
        }

        public int GetDistance(Coordinate a, Coordinate b) {
            int dstX = Math.Abs(a.x - b.x);
            int dstY = Math.Abs(a.y - b.y);

            if (dstX > dstY) { return 14 * dstY + 10 * (dstX - dstY); }
            return 14*dstX + 10 * (dstY - dstX);
        }

        public void ReconstructPath() {
            Console.WriteLine("reconstructing path");
            List<Cell> path = new List<Cell>();
            Cell c = grid[endCoords.x, endCoords.y];

            while (c != grid[startCoords.x, startCoords.y]) {
                path.Add(c);
                c.fillColourIndex = 4;
                c = grid[c.parentIndex.x, c.parentIndex.y];
            }
            path.Add(grid[startCoords.x, startCoords.y]);
            path.Reverse();
            Refresh();
        }

        public void FindPath() {
            List<Cell> openSet = new List<Cell>();
            HashSet<Cell> closedSet = new HashSet<Cell>();
            openSet.Add(grid[startCoords.x, startCoords.y]); // add the start cell to the open set

            while (openSet.Count > 0) {
                Cell c = openSet[0];
                for (int i = 1; i < openSet.Count; i++) {
                    if (openSet[i].FCost() < c.FCost() || openSet[i].FCost() == c.FCost()) {
                        if (openSet[i].hCost < c.hCost) {
                            Console.WriteLine($"open set[{i}] fcost = {openSet[i].FCost()}");
                            Console.WriteLine($"c fcost = {c.FCost()}");
                            c = openSet[i];
                        }
                    }
                }

                openSet.Remove(c);
                closedSet.Add(c);

                Console.WriteLine($"Removed cell {c.index.ToString()} from openset and added it to closed set");

                if (c.index.Equals(endCoords)) {
                    ReconstructPath();
                    return;
                }

                List<Cell> surroundingCells = ExploreCell(c.index);

                if (surroundingCells.Count == 0) {
                    Console.WriteLine("No possible explorable cells");
                    canEditGrid = true;
                    return;
                }

                foreach (Cell n in surroundingCells) {
                    if (closedSet.Contains(n)) {
                        Console.WriteLine("Cell already in closed set");
                        continue;
                    }

                    int newMovementCostToN = c.gCost + GetDistance(c.index, n.index);
                    if (newMovementCostToN < n.gCost || !openSet.Contains(n)) {
                        n.gCost = newMovementCostToN;
                        n.hCost = GetDistance(n.index, endCoords);
                        n.parentIndex = c.index;

                        if (!openSet.Contains(n)) {
                            openSet.Add(n);
                        }
                    }
                }
                Refresh();
            }
        }

        public List<Cell> ExploreCell(Coordinate c) { 
            Console.WriteLine($"exploring cell {c.ToString()}");
            List<Cell> neighbours = new List<Cell>();

            for (int i = -1; i <= 1; i++) {
                for (int j = -1; j <= 1; j++) {
                    if (i == 0 && j == 0 ||
                        c.x + i > grid.GetLength(0) - 1 ||
                        c.y + j > grid.GetLength(1) - 1 ||
                        c.x + i < 0 ||
                        c.y + j < 0 ||
                        grid[c.x + i, c.y + j].type == CellType.Block ) {
                        Console.WriteLine($"Cell inaccessible at {c.x + i}, {c.y + j}");
                        continue; 
                    }

                    // as long as a neighbour is inside the grid and not the cell that was passed in, it is added to the list
                    neighbours.Add(grid[c.x + i, c.y + j]);
                }
            }

            Console.WriteLine($"Neighbours list is of length: {neighbours.Count}");
            return neighbours;
        }

        public AStarPathfinding() {
            InitializeComponent();
        }

        private void AStarPathfinding_Load(object sender, EventArgs e) {
            Coordinate cellCoords = new Coordinate(0, 0);

            for (int i = 0; i < arrayLen; i++) {
                for (int j = 0; j < arrayLen; j++) {
                    cellCoords.Set(i, j);
                    Cell c = new Cell(cellCoords, 0, 0);
                    grid[i, j] = c;
                }
            }

            ResetGrid();
        }

        private void AStarPathfinding_Resize(object sender, EventArgs e) {
            Size = new Size(1020, 1050);
        }

        private void AStarPathfinding_Activated(object sender, EventArgs e) {
            Size = new Size(1020, 1050);
        }

        private void AStarPathfinding_Paint(object sender, PaintEventArgs e) {
            Graphics g = e.Graphics;
            Rectangle rect = new Rectangle();
            SolidBrush b = new SolidBrush(Color.White);

            if (gridIsConstructed) {
                for (int i = 0; i < arrayLen; i++) {
                    for (int j = 0; j < arrayLen; j++) {
                        rect.X = (i * gridResolution);
                        rect.Y = (j * gridResolution);
                        rect.Width = gridResolution;
                        rect.Height = gridResolution;

                        b.Color = colourArray[grid[i, j].fillColourIndex];
                        g.FillRectangle(b, rect);
                        g.DrawRectangle(blackPen, rect);
                    }
                }
            }
        }

        private void AStarPathfinding_Click(object sender, EventArgs e) {
            Point ptCursor = Cursor.Position;
            ptCursor = PointToClient(ptCursor);

            int mpX = (int)Math.Floor(ptCursor.X / (float)gridResolution);
            int mpY = (int)Math.Floor(ptCursor.Y / (float)gridResolution);

            Coordinate mousePos = new Coordinate(mpX, mpY);
            if (grid[mpX, mpY].type == CellType.Empty && canEditGrid) {
                grid[mpX, mpY].fillColourIndex = grid[mpX, mpY].fillColourIndex == 0 ? 1 : 0;
                Refresh();
            }
        }

        private void AStarPathfinding_KeyPress(object sender, KeyPressEventArgs e) {
            switch (e.KeyChar) {
                case ' ':
                    canEditGrid = false;
                    for (int i = 0; i < arrayLen; i++) {
                        for (int j = 0; j < arrayLen; j++) {
                            if (grid[i, j].fillColourIndex == 1) {
                                grid[i, j].type = CellType.Block;
                                Console.WriteLine($"Marked cell {i}, {j} as block");
                            }
                        }
                    }
                    break;
                case 'f':
                    if (!canEditGrid) { FindPath(); }
                    break;
                case 'r':
                    gridIsConstructed = false;
                    ResetGrid();
                    break;
                default:
                    break;
            }
        }
    }

    public struct Coordinate {
        public int x, y;

        public Coordinate(int inX, int inY) { 
            x = inX; 
            y = inY;
        }

        public override string ToString() => $"({x}, {y})";

        public bool Equals(Coordinate c) { 
            return c.x == x && c.y == y;
        }

        public void Set(Coordinate c) {
            x = c.x;
            y = c.y;
        }

        public void Set(int _x, int _y) {
            x = _x;
            y = _y;
        }
    }

    public enum CellType { 
        Empty,
        Block,
        Start,
        Target,
        Selected,
        Active,
        Visited
    }

    public class Cell {
        public Coordinate index, parentIndex;
        public int hCost, gCost, fillColourIndex;
        public CellType type = CellType.Empty;


        public Cell(Coordinate _index, int _hCost, int _gCost) {
            this.index = _index;
            this.parentIndex.Set(0, 0);
            this.hCost = _hCost;
            this.gCost = _gCost;
        }

        public int FCost() {
            return hCost + gCost;
        }
    }

}

