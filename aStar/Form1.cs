namespace aStar {
    public partial class AStarPathfinding : Form
    {
        const int screenResolution = 1000;
        const int gridResolution = 50;
        const int arrayLen = screenResolution / gridResolution;
        Pen blackPen = new Pen(Color.FromArgb(0, 0, 0));
        Pen redPen = new Pen(Color.FromArgb(255, 0, 0));
        Pen greenPen = new Pen(Color.FromArgb(0, 255, 0));
        Pen bluePen = new Pen(Color.FromArgb(0, 0, 255));
        Color[] colourArray = { Color.White, Color.Black, Color.Blue, Color.Green, Color.LightBlue, Color.LightSalmon };

        Coordinate startCoords, endCoords, selectedCoords;

        bool gridIsConstructed = false;
        bool canEditGrid = true;

        Cell[,] grid = new Cell[arrayLen, arrayLen];

        public (int gCost, int hCost) CalculateDistanceValues(Coordinate currentLocation) {
            int startAbsX, startAbsY, endAbsX, endAbsY, outGCost, outHCost;
            startAbsX = Math.Abs(startCoords.x - currentLocation.x) * Math.Abs(startCoords.x - currentLocation.x);
            startAbsY = Math.Abs(startCoords.y - currentLocation.y) * Math.Abs(startCoords.y - currentLocation.y);
            endAbsX = Math.Abs(endCoords.x - currentLocation.x) * Math.Abs(endCoords.x - currentLocation.x);
            endAbsY = Math.Abs(endCoords.y - currentLocation.y) * Math.Abs(endCoords.y - currentLocation.y);
            outGCost = (int)Math.Sqrt(startAbsX + startAbsY);
            outHCost = (int)Math.Sqrt(endAbsX + endAbsY);
            return (outGCost, outHCost);
        }

        public void StepThroughPathfinding() {
            Console.WriteLine($"Exploring Cell {selectedCoords.x}, {selectedCoords.y}");
            for (int i = -1; i < 2; i++) {
                for (int j = -1; j < 2; j++) {
                    if (i == 0 && j == 0 || 
                        grid[selectedCoords.x + i, selectedCoords.y +j].type == CellType.Block || 
                        selectedCoords.x + i > grid.GetLength(0) || 
                        selectedCoords.y + j > grid.GetLength(1)) continue;
                    (int gCost, int hCost) = CalculateDistanceValues(grid[selectedCoords.x + i, selectedCoords.y + j].index);

                    grid[selectedCoords.x + i, selectedCoords.y + j].gCost = gCost;
                    grid[selectedCoords.x + i, selectedCoords.y + j].hCost = hCost;

                    Console.WriteLine($"gCost: {gCost}\n hCost: {hCost}\n fCost: {gCost + hCost}");

                    grid[selectedCoords.x + i, selectedCoords.y + j].fillColourIndex = 5;
                }
            }
            Refresh();
        }

        public AStarPathfinding()
        {
            InitializeComponent();
        }

        private void AStarPathfinding_Load(object sender, EventArgs e) {
            Coordinate cellCoords = new Coordinate(0, 0);
            Coordinate prevCellCoords = new Coordinate(0, 0);

            // build the grid logically
            for (int i = 0; i < arrayLen; i++) {
                for (int j = 0; j < arrayLen; j++) {
                    cellCoords.x = i*gridResolution;
                    cellCoords.y = j*gridResolution;
                    Cell c = new Cell(cellCoords, prevCellCoords, 0, 0);
                    grid[i, j] = c;
                }
            }

            Random rand = new Random();
            int startX, startY, endX, endY;
            startX = rand.Next(arrayLen - 1);
            startY = rand.Next(arrayLen - 1);
            endX = startX;
            endY = startY;

            while (endX == startX) { 
                endX = rand.Next(arrayLen - 1);
            }

            grid[startX, startY].fillColourIndex = 2;
            grid[startX, startY].type = CellType.Start;
            startCoords.x = startX;
            startCoords.y = startY;
            selectedCoords.x = startX;
            selectedCoords.y = startY;

            while (endY == startY) {
                endY = rand.Next(arrayLen - 1);
            }

            grid[endX, endY].fillColourIndex = 3;
            grid[endX, endY].type = CellType.Target;
            endCoords.x = endX;
            endCoords.y = endY;

            gridIsConstructed = true;
        }

        private void AStarPathfinding_Activated(object sender, EventArgs e) { }

        private void AStarPathfinding_Paint(object sender, PaintEventArgs e) {
            Graphics g = e.Graphics;

            if (gridIsConstructed) { 
                // draw the grid
                for (int i = 0; i < arrayLen; i++) {
                    for (int j = 0; j < arrayLen; j++) {
                        Rectangle rect = new Rectangle();
                        SolidBrush b = new SolidBrush(Color.White);
                        rect.X = grid[i, j].index.x;
                        rect.Y = grid[i, j].index.y;
                        rect.Width = gridResolution;
                        rect.Height = gridResolution;

                        b.Color = colourArray[grid[i, j].fillColourIndex];
                        g.FillRectangle(b, rect); 
                        g.DrawRectangle(blackPen, grid[i, j].index.x, grid[i,j].index.y, gridResolution, gridResolution);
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
                    StepThroughPathfinding();
                    break;
                case 'n':
                    StepThroughPathfinding();
                    break;
                case 'r':
                    // reset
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
    }

    public enum CellType { 
        Empty,
        Block,
        Start,
        Target,
        Selected,
        Active
    }

    public class Cell {
        public Coordinate index, parentIndex;
        public int hCost, gCost;
        public int fillColourIndex;
        public CellType type = CellType.Empty;

        public Cell(Coordinate inIndex, Coordinate inParentIndex, int inHCost, int inGCost) {
            this.index = inIndex;
            this.parentIndex = inParentIndex;
            this.hCost = inHCost;
            this.gCost = inGCost;
        }
    }

}

