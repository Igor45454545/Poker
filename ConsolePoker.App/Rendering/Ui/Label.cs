
namespace ConsolePoker.App.Rendering {
    public class Label : IDrawable {
        public string Text { get; set; }
        public ConsoleColor Foreground { get; }
        public ConsoleColor Background { get; }
        public Label(string text, ConsoleColor foreground = ConsoleColor.Black, ConsoleColor background = ConsoleColor.White) {
            Text = text;
            Foreground = foreground;
            Background = background;
        }

        public void Set(string newText) {
            Text = newText;
        }
        public Cell[,] ToElement()
        {
            Cell[,] item = new Cell[1, Text.Length];
            for (int x=0; x<Text.Length; x++) {
                item[0, x] = new Cell(Text[x], Foreground, Background);
            }
            return item;
        }
    }
}