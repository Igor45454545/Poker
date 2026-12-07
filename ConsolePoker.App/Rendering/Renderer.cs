namespace ConsolePoker.App.Rendering {
    public class Renderer {
        private Canvas _canvas;
        private Scene _activeScene;
        // public int ScreenResizeDelay = 50;

        public Renderer(Scene activeScene) {
            _canvas = new Canvas(new Vector2Int(Console.WindowWidth, Console.WindowHeight));
            _activeScene = activeScene;
            // Start
            Console.BackgroundColor = Theme.Background;
            Console.Clear();
            Console.CursorVisible = false;           
            Console.OutputEncoding = System.Text.Encoding.UTF8;
        }
        public void Render(){
            if (_canvas.Size.Y != Console.WindowHeight || _canvas.Size.X != Console.WindowWidth) {
                Console.BackgroundColor = Theme.Background;
                Console.Clear();
                _canvas.Resize(new Vector2Int(Console.WindowWidth, Console.WindowHeight));
            }
            foreach (GameObject gameObject in _activeScene.GameObjects) {
                CopyGameObjectToCanvas(gameObject);
            }
            _canvas.Draw();
        }
        public void CopyGameObjectToCanvas(GameObject gameObject) {
            Cell[,] gameObjectCells = gameObject.Drawable.ToElement();
            // go => gameObject
            int goWidth = gameObjectCells.GetLength(1);
            int goHeight = gameObjectCells.GetLength(0);

            int col = (int)gameObject.Anchor % 3;
            int row = (int)gameObject.Anchor / 3;
            Vector2Int startLoc = new Vector2Int(
                col == 0 ? 0 : col == 1 ? (_canvas.Size.X-goWidth) / 2 : _canvas.Size.X-goWidth,
                row == 0 ? 0 : row == 1 ? (_canvas.Size.Y-goHeight) / 2 : _canvas.Size.Y-goHeight
            );
            Vector2Int offset = new Vector2Int(
                col == 2 ? -gameObject.Offset.X : gameObject.Offset.X, 
                row == 2 ? -gameObject.Offset.Y : gameObject.Offset.Y
            );
            _canvas.CopyCells(startLoc+offset, gameObjectCells);
        }

        public Vector2Int GetGameObjectPosition(GameObject gameObject) {
            // ToDo when animations
            return new Vector2Int();
        }

        public void ChangeActiveScene(Scene scene) {
            // Check if Render() after changing scene is necessary
            _activeScene = scene;
            // Render();
        }
       
    }
}