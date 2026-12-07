namespace ConsolePoker.App.Rendering {
    public readonly record struct Vector2Int(int X, int Y) {
        public static Vector2Int operator +(Vector2Int a, Vector2Int b)
            => new(a.X + b.X, a.Y + b.Y);
    }
}
