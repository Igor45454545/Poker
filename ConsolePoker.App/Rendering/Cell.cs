namespace ConsolePoker.App.Rendering {
    public class Cell {
        public char Value { get; }
        public ConsoleColor Foreground { get; }
        public ConsoleColor Background { get; }

        public Cell(char value = ' ', ConsoleColor foreground = Theme.Foreground, ConsoleColor background = Theme.Background) {
            Value = value;
            Foreground = foreground;
            Background = background;
        }
        public void Draw() {
            Console.ForegroundColor = Foreground;
            Console.BackgroundColor = Background;
            Console.Write(Value);
        }
        // Checking if two cells are alike
        public bool SameAs(Cell other) {
            if (other == null) { return false; }
            return Value == other.Value && Foreground == other.Foreground && Background == other.Background;
        }
    }
}