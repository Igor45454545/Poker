using ConsolePoker.Rendering;
using ConsolePoker.CardObject;

namespace ConsolePoker
{
    class Program {
         static void Main(string[] args)
        {
            Console.Clear();           
            Console.OutputEncoding = System.Text.Encoding.UTF8;



            int height = 28;
            int width = 120;
            Canvas canvas = new Canvas(height, width);
           
            Card aceHearts = new Card(Suit.Hearts, Rank.Ace);
            Card tenSpades = new Card(Suit.Spades, Rank.Ten);
            CardView aceHeartsView = new CardView(aceHearts, false);
            CardView tenSpadesView = new CardView(tenSpades, false);
            CardView aceHeartsViewHidden = new CardView(aceHearts, true);

            canvas.AddElement(1, 1, aceHeartsView);
            canvas.AddElement(14, 1, tenSpadesView);
            canvas.AddElement(27, 1, aceHeartsViewHidden);
            canvas.PrintCanvas();
            // Console.ForegroundColor = ConsoleColor.White;
            // Console.BackgroundColor = ConsoleColor.Black;
        }
        
    }

}