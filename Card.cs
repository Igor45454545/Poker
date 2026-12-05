using System;

namespace ConsolePoker.CardBuilder
{
    public enum Suit {
        Hearts = '♥',
        Diamonds = '♦',
        Clubs = '♣',
        Spades = '♠'
    }
    public enum Rank {
        Ace = 1, Two = 2, Three = 3, Four = 4, Five = 5,
        Six = 6, Seven = 7, Eight = 8, Nine = 9, Ten = 10,
        Jack = 11, Queen = 12, King = 13
    }
    public class Card {
        public Suit Suit { get; }
        public Rank Rank { get; }
        public int value { get; }
        public ConsoleColor color { get; }

        public Card(Suit suit, Rank rank){
            Suit = suit;
            Rank = rank;
            value = (int)rank;
            if(Suit == Suit.Hearts || Suit == Suit.Diamonds) {
                color = ConsoleColor.Red;
            } else if (Suit == Suit.Clubs || Suit == Suit.Spades) {
                color = ConsoleColor.Black;
            }
        }

        public string RankSymbol => Rank switch
        {
            Rank.Ace   => "A",
            Rank.Jack  => "J",
            Rank.Queen => "Q",
            Rank.King  => "K",
            _          => ((int)Rank).ToString()
        };

        public void PrintCard(){
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine($"╭──────────╮");
            Console.Write($"│ ");
            Console.ForegroundColor = color;
            Console.Write(RankSymbol);
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine($"        │");
            Console.Write($"│ ");
            Console.ForegroundColor = color;
            Console.Write((char)Suit);
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine($"        │");
            Console.WriteLine($"│          │");
            Console.WriteLine($"│          │");
            Console.WriteLine($"│          │");
            Console.Write($"│        ");
            Console.ForegroundColor = color;
            Console.Write((char)Suit);
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine($" │");
            Console.Write($"│        ");
            Console.ForegroundColor = color;
            Console.Write(RankSymbol);
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine($" │");
            Console.WriteLine($"╰──────────╯");
            Console.ForegroundColor = ConsoleColor.Black;
        }
    }
}