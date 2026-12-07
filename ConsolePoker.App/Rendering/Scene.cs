namespace ConsolePoker.App.Rendering
{
    public class Scene
    {
        public string Name;
        public List<GameObject> GameObjects { get; } = new List<GameObject>();

        public Scene(string name = "example_scene") {
            Name = name;
            Add(new GameObject(new Label(Name), Anchor.Top));
        }
        public void Add(GameObject gameObject) {
            GameObjects.Add(gameObject);
        }
        public void Remove(GameObject gameObject) {
            GameObjects.Remove(gameObject);
        }
    }
}