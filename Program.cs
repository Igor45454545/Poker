using ConsolePoker.Rendering;
using ConsolePoker.CardObject;

namespace ConsolePoker
{
    class Program {
         static void Main(string[] args)
        {
            // Start
            Console.Clear();
            Console.CursorVisible = false;           
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            // Create Canvas
            int CanvasHeight = Console.WindowHeight-1;
            int CanvasWidth = Console.WindowWidth;
            Canvas canvas = new Canvas(CanvasHeight, CanvasWidth);

            // Cards and containers
            Card aceHearts = new Card(Suit.Hearts, Rank.Ace);
            Card tenSpades = new Card(Suit.Spades, Rank.Ten);
            CardView aceHeartsView = new CardView(aceHearts, false);
            CardView tenSpadesView = new CardView(tenSpades, false);
            CardView aceHeartsViewHidden = new CardView(aceHearts, true);
            List<IDrawable> cards = new List<IDrawable>();
            cards.Add(aceHeartsView);
            cards.Add(tenSpadesView);
            cards.Add(aceHeartsViewHidden);
            Container container = new Container(cards, -6, Direction.Row, Anchor.Bottom);           
            // Container container2 = new Container(cards, 0, Direction.Row, Anchor.TopLeft);           

            canvas.AddSceneItem(container, container.Anchor, 1, 1);
            // canvas.AddSceneItem(container2, container2.Anchor);

            // Update Canvas
            canvas.Render();
            
            while (true) {
                if (CanvasHeight != Console.WindowHeight-1 || CanvasWidth != Console.WindowWidth) {
                    Console.Clear();
                    CanvasHeight = Console.WindowHeight-1;
                    CanvasWidth = Console.WindowWidth;
                    canvas.Resize(CanvasHeight, CanvasWidth);
                }
                canvas.Render();
                if (Console.KeyAvailable && Console.ReadKey().Key == ConsoleKey.Spacebar) {
                    cards.Add(aceHeartsViewHidden);
                }
                Thread.Sleep(0);
            }
        }
        
    }

}