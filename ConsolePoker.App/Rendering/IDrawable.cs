namespace ConsolePoker.App.Rendering
{
    public interface IDrawable
    {
        Cell[,] ToElement();
    }
}