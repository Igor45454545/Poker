using ConsolePoker.Core.Game;

namespace ConsolePoker.App.Rendering.Views
{
    public class CardView : IDrawable {
        public Card Card { get; }
        public bool Hidden { get; set; } = true;
        public CardView(Card card, bool hidden = true){
            Card = card;
            Hidden = hidden;
        }

        public Cell[,] ToElement() {
            string[] cardFaceUp =
                ["╭──────────╮",
                $"│ {Card.RankSymbol.PadRight(9)}│",
                $"│ {(char)Card.Suit}        │",
                 "│          │",
                 "│          │",
                 "│          │",
                $"│        {(char)Card.Suit} │",
                $"│{Card.RankSymbol.PadLeft(9)} │",
                 "╰──────────╯"];
            string[] cardFaceDown =
                ["╭──────────╮",
                 "│╭────────╮│",
                 "││xxxxxxxx││",
                 "││xxxxxxxx││",
                 "││xxxxxxxx││",
                 "││xxxxxxxx││",
                 "││xxxxxxxx││",
                 "│╰────────╯│",
                 "╰──────────╯"];
            
            string [] cardTable = Hidden ? cardFaceDown : cardFaceUp;
            Cell[,] cardElement = new Cell[cardTable.Length, cardTable[0].Length];
            ConsoleColor suitColor = Card.IsRed ? ConsoleColor.Red : ConsoleColor.Black;
            for(int y=0; y<cardTable.Length; y++) {
                for(int x=0; x<cardTable[0].Length; x++) {
                    char c = cardTable[y][x];
                    if (c == (char)Card.Suit || Card.RankSymbol.Contains(c)) {
                        cardElement[y, x] = new Cell(c, suitColor, ConsoleColor.White);
                    } else if (c == 'x') {
                        cardElement[y, x] = new Cell(c, ConsoleColor.Red, ConsoleColor.White);
                    } else {
                        cardElement[y, x] = new Cell(c, ConsoleColor.Black, ConsoleColor.White);
                    }
                }
            }    

            return cardElement;
        }
        
    }
}