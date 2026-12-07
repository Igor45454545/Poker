namespace ConsolePoker.App.Rendering {
    public class Canvas {
        private Cell[,] _cells;
        private Cell[,] _previousCells;
        public Vector2Int Size { get; private set; }

        public Canvas(Vector2Int size) {
            Resize(size);
        }
        // Set using new empty Cell
        public void Set(Vector2Int pos , char value = ' ', ConsoleColor foreground = Theme.Foreground, ConsoleColor background = Theme.Background) {
            SetWithCell(pos, new Cell(value, foreground, background));
        }
        // Set using existing Cell
        public void SetWithCell(Vector2Int pos, Cell cell) {
            if (!IsInside(pos)) { return; } 
            _cells[pos.Y, pos.X] = cell;
        }
        public void Clear(Vector2Int pos) {
            SetWithCell(pos, new Cell());
        }
        public void ClearAll() {
            for (int y=0; y<Size.Y; y++) {
                for (int x=0; x<Size.X; x++) {
                    Clear(new Vector2Int(x, y));
                }
            }
        }
        public void Resize(Vector2Int size) {
            _cells = new Cell[size.Y, size.X];
            Size = size;
            _previousCells = null;
            ClearAll();
        }
        // Copying ready Cells on to canvas
        public void CopyCells(Vector2Int startPoint, Cell[,] cells) {
            int eWidth = cells.GetLength(1);
            int eHeight = cells.GetLength(0);
            for (int ey=0; ey<eHeight; ey++) {
                for (int ex=0; ex<eWidth; ex++) {
                    Cell cell = cells[ey, ex];
                    if (cell == null) { continue; }
                    SetWithCell(new Vector2Int(startPoint.X+ex, startPoint.Y+ey), cell);
                }
            }
        }
        public void Draw() {
            bool interrupted = false;
            try {
                for (int y=0; y<Size.Y; y++) {
                    for (int x=0; x<Size.X; x++) {
                        if (y==Size.Y-1 && x==Size.X-1) { continue; }
                        if (_previousCells == null || !_cells[y, x].SameAs(_previousCells[y, x])) {
                            Console.SetCursorPosition(x, y);
                            _cells[y, x].Draw();
                        }
                    }
                }
            }
            // Check if Draw was interrupted with resizing 
            catch (ArgumentOutOfRangeException) { interrupted = true; }
            finally {
                // Previous frame not saved if interrupted
                if (interrupted) { _previousCells = null; }
                else {
                    // Save previous draw
                    _previousCells = _cells;
                }
                // Create new empty canvas
                _cells = new Cell[Size.Y, Size.X];
                ClearAll();
                Console.ResetColor();
            }
        }

        public bool IsInside(Vector2Int pos) {
            return pos.X < Size.X && pos.Y < Size.Y && pos.X >= 0 && pos.Y >= 0;
        }
    }
}