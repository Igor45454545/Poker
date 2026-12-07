using ConsolePoker.Core.Game;

namespace ConsolePoker.App.Rendering.Views
{
    public class DeckView : IDrawable {
        public Deck Deck;
        public int Count => Deck.Count;

        public DeckView(Deck deck)
        {
            Deck = deck;
        }

        public Cell[,] ToElement() {
            string[] cardFaceDown =
                ["╭──────────╮",
                 "│╭────────╮│",
                 "││xxxxxxxx││",
                 "││xxxxxxxx││",
                 "││xxxxxxxx││",
                 "││xxxxxxxx││",
                 "││xxxxxxxx││",
                 "│╰────────╯│",
                 "╰──────────╯",
                 "╰──────────╯",
                 "╰──────────╯",
                 "╰──────────╯",
                 "╰──────────╯"];

            int deckSize = Count/10;
            Cell[,] cardElement = new Cell[cardFaceDown.Length+deckSize, cardFaceDown[0].Length];
            for(int y=0; y<cardFaceDown.Length; y++) {
                if (y>deckSize+8) { continue; }
                for(int x=0; x<cardFaceDown[0].Length; x++) {
                    char c = cardFaceDown[y][x];
                    if (c == 'x') { cardElement[y, x] = new Cell(c, ConsoleColor.Red, ConsoleColor.White); }
                    else { cardElement[y, x] = new Cell(c, ConsoleColor.Black, ConsoleColor.White); }
                }
            }    
            return cardElement;
        }

    }
}