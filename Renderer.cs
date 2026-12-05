
using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;

namespace ConsolePoker.Rendering {
    public class Cell {
        public char CellChar { get; set; }
        public ConsoleColor Foreground { get; set; }
        public ConsoleColor Background { get; set; }

        public Cell(char cellChar, ConsoleColor foreground, ConsoleColor background) {
            CellChar = cellChar;
            Foreground = foreground;
            Background = background;
        }
        public void Set(char cellChar, ConsoleColor foreground, ConsoleColor background) {
            CellChar = cellChar;
            Foreground = foreground;
            Background = background;
        }
        public void PrintCell() {
            Console.ForegroundColor = Foreground;
            Console.BackgroundColor = Background;
            Console.Write($"{CellChar}");
            Console.ResetColor();
        }
    }

    public class Canvas {
        public Cell[,] Cells;
        public int Height;
        public int Width;
        public ConsoleColor DefaultBackground = ConsoleColor.White;
        public ConsoleColor DefaultForeground = ConsoleColor.Black;

        public Canvas(int height, int width) {
            Cells = new Cell[height, width];
            Height = height;
            Width = width;
            ClearCanvas();
        }

        public void PrintCanvas() {
            for (int y=0; y<Height; y++) {
                Console.SetCursorPosition(0, y);
                for (int x=0; x<Width; x++) {
                    Cells[y, x].PrintCell();
                }
            }
        }

        public void Set(int x, int y, char cellChar, ConsoleColor foreground, ConsoleColor background) {
            if (x >= Width || y >= Height || x < 0 || y < 0) {
                return;
            } 
            Cells[y, x] = new Cell(cellChar, foreground, background);
        }

        public void Clear(int x, int y) {
            Set(x, y, ' ', DefaultForeground, DefaultBackground);
        }
        public void ClearCanvas() {
            for (int y=0; y<Height; y++) {
                for (int x=0; x<Width; x++) {
                    Clear(x, y);
                }
            }
        }

        public void AddText(int startX, int startY, string text, ConsoleColor foreground, ConsoleColor background) {
            for (int i=0; i<text.Length; i++) {
                Set(i+startX, startY, text[i], foreground, background);
            }
        }

        public void AddElement(int startX, int startY, Cell[,] elementCells) {
            int eWidth = elementCells.GetLength(1);
            int eHeight = elementCells.GetLength(0);
            for (int ey=0; ey<eHeight; ey++) {
                for (int ex=0; ex<eWidth; ex++) {
                    Cell cell = elementCells[ey, ex];
                    if (cell == null) { continue; }
                    Set(startX+ex, startY+ey, cell.CellChar, cell.Foreground, cell.Background);
                }
            }
        }

    }
}