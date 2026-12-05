using System;
using ConsolePoker.CardBuilder;

namespace ConsolePoker
{
    class Program {
         static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Card testCard = new Card(Suit.Hearts, Rank.Queen);
            Card testCard2 = new Card(Suit.Spades, Rank.Queen);
            testCard.PrintCard();
            testCard2.PrintCard();







            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
        }
        
    }

}