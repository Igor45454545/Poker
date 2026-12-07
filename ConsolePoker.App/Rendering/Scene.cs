namespace ConsolePoker.Rendering
{
    public class SceneElement
    {
        public IDrawable Item;
        public Anchor Anchor;
        public int OffsetX;
        public int OffsetY;

        public SceneElement(IDrawable item, Anchor anchor = Anchor.TopRight, int offsetX = 0, int offsetY = 0) {
            Item = item;
            Anchor = anchor;
            OffsetX = offsetX;
            OffsetY = offsetY;
        }
    }
    public class Scene
    {
        
    }
}