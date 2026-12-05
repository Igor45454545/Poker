namespace ConsolePoker.Rendering {
    public enum Direction {
        Row,
        Column    
    }
    public enum Anchor {
        TopLeft,
        Top,
        TopRight,
        Left,
        Center,
        Right,
        BottomLeft,
        Bottom,
        BottomRight
    }
    public class Container : IDrawable {
        public List<IDrawable> Objects { get; set; }
        public int Gap { get; set; }
        public Direction Direction { get; }
        public Anchor Anchor { get; }
        public Container(List<IDrawable> objects, int gap, Direction direction, Anchor anchor){
            Objects = objects;
            Gap = gap;
            Direction = direction;
            Anchor = anchor;
        }
        public Cell[,] ToElement() {
            int totalMain = 0;
            int maxCross = 0;
            int gap = Gap;
            bool isRow = Direction == Direction.Row;

            List<Cell[,]> loadedElements = new List<Cell[,]>();
            foreach(IDrawable objectElement in Objects) {
                Cell[,] cells = objectElement.ToElement();
                loadedElements.Add(cells);
                
                int main = isRow ? cells.GetLength(1) : cells.GetLength(0);
                int cross = isRow ? cells.GetLength(0) : cells.GetLength(1);
                totalMain += main;
                maxCross = cross > maxCross ? cross : maxCross;
                gap = gap > -main ? gap : -main + 1;
            }

            if (loadedElements.Count > 1) { totalMain += gap * (loadedElements.Count - 1); } 
            Cell[,] element = new Cell[isRow ? maxCross : totalMain, isRow ? totalMain : maxCross];
            int ox = 0;
            int oy = 0;

            foreach(Cell[,] cells in loadedElements) {
                for (int y=0; y<cells.GetLength(0); y++) {
                    for (int x=0; x<cells.GetLength(1); x++) {
                        if (cells[y, x] == null) { continue; }
                        element[y+oy, x+ox] = cells[y, x];
                    }
                }
                ox += isRow ? cells.GetLength(1) + gap : 0;
                oy += isRow ? 0 : cells.GetLength(0) + gap;
            }
            return element;
        }
    }
}