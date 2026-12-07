namespace ConsolePoker.App.Rendering {
    public class GameObject {
        public IDrawable Drawable { get; }
        public List<IBehaviour> Behaviours { get; } = new List<IBehaviour>();
        public Anchor Anchor { get; set; }
        public Vector2Int Offset { get; set; }
        
        public GameObject(IDrawable drawable, Anchor anchor = default, Vector2Int offset = default) {
            Drawable = drawable;
            Anchor = anchor;
            Offset = offset;
        }
        
        public void AddBehaviour(IBehaviour behaviour) {
            Behaviours.Add(behaviour);
        }

        public void RemoveBehaviour(IBehaviour behaviour) {
            Behaviours.Remove(behaviour);
        }
    }
}