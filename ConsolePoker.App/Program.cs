using ConsolePoker.App.Rendering;

namespace ConsolePoker
{
    class Program {
        static void Main(string[] args)
        {
            // Reseting Color after it stops working
            Console.CancelKeyPress += (sender, e) => { Console.ResetColor(); };
            AppDomain.CurrentDomain.ProcessExit += (sender, e) => { Console.ResetColor(); };

            // Start
            Scene scena1 = new Scene("Scena 1");
            Renderer Renderer = new Renderer(scena1);
            
            while (true) {
                Renderer.Render();
                // if (Console.KeyAvailable && Console.ReadKey().Key == ConsoleKey.Spacebar) {
                    // Hand.Add(new CardView(Deck.Draw(), false));
                // }
                // Thread.Sleep(Renderer.ScreenResizeDelay);
            }
        }
    }
}