using ConsolePoker.Rendering.Views;
using ConsolePoker.Rendering;
using ConsolePoker.Game;

namespace ConsolePoker
{
    class Program {
         static void Main(string[] args)
        {
            // Reseting Color after it stops working
            Console.CancelKeyPress += (sender, e) => { Console.ResetColor(); };
            AppDomain.CurrentDomain.ProcessExit += (sender, e) => { Console.ResetColor(); };

            // Start
            Console.Clear();
            Console.CursorVisible = false;           
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            // Create Canvas
            int CanvasHeight = Console.WindowHeight-1;
            int CanvasWidth = Console.WindowWidth;
            Canvas canvas = new Canvas(CanvasHeight, CanvasWidth);

            // Cards and containers
            // Card aceHearts = new Card(Suit.Hearts, Rank.Ace);
            // Card tenSpades = new Card(Suit.Spades, Rank.Ten);
            // CardView aceHeartsView = new CardView(aceHearts, false);
            // CardView tenSpadesView = new CardView(tenSpades, false);
            // CardView aceHeartsViewHidden = new CardView(aceHearts, true);
            // cards.Add(aceHeartsView);
            // cards.Add(tenSpadesView);
            // cards.Add(aceHeartsViewHidden);
            // canvas.AddSceneItem(container2, container2.Anchor);

            Deck Deck = new Deck();
            DeckView DeckView = new DeckView(Deck);
            canvas.AddElementAnchored(DeckView, Anchor.TopLeft);
            canvas.AddSceneItem(DeckView, Anchor.TopLeft);
            Label test = new Label("Player 1");
            canvas.AddElementAnchored(test, Anchor.Bottom);
            canvas.AddSceneItem(test, Anchor.Bottom);
            
            // Player Hand
            List<IDrawable> Hand = new List<IDrawable>();
            Container container = new Container(Hand, 2, Direction.Row, Anchor.Bottom);           
            canvas.AddSceneItem(container, container.Anchor, 0, 1);
            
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
                    Hand.Add(new CardView(Deck.Draw(), false));
                }
                Thread.Sleep(0);
            }

            Console.ResetColor();
        }
        
    }

}