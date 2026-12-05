using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using ConsolePoker.CardBuilder;
using ConsolePoker.Rendering;

namespace ConsolePoker
{
    class Program {
         static void Main(string[] args)
        {
            Console.Clear();
            // Console.BackgroundColor = ConsoleColor.White;
            
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Card testCard = new Card(Suit.Hearts, Rank.Queen);
            // Card testCard2 = new Card(Suit.Spades, Rank.Queen);
            // testCard.PrintCard();
            // testCard2.PrintCard();

            Cell[,] testElement = new Cell[5, 15];
            for (int y=0; y<5; y++)
            {
                for (int x=0; x<15; x++)
                {
                    testElement[y, x] = new Cell('$', ConsoleColor.Green, ConsoleColor.White);
                }
            }
            testElement[2, 7] = null;

            int height = 28;
            int width = 120;
            Canvas canvas = new Canvas(height, width);
            for (int y=0; y<height; y++) {
                for (int x=0; x<width; x++) {
                    if( y>2 && y < 12 && x>2 && x<24) {
                        canvas.Set(x, y, '#', ConsoleColor.Blue, ConsoleColor.White);
                    }
                }
            }
            canvas.AddElement(110, 25, testElement);
            canvas.Set(0, 5, 'X', ConsoleColor.Red, ConsoleColor.White);
            canvas.Set(119, 5, 'X', ConsoleColor.Red, ConsoleColor.White);
            canvas.Set(5, 27, 'X', ConsoleColor.Red, ConsoleColor.White);
            canvas.AddText(40, 10, "Player 1", ConsoleColor.Black, ConsoleColor.White);
            canvas.PrintCanvas();




            // Console.ForegroundColor = ConsoleColor.White;
            // Console.BackgroundColor = ConsoleColor.Black;
        }
        
    }

}