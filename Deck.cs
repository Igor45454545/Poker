using System.Linq.Expressions;

namespace ConsolePoker.Game {
    public class Deck
    {
        private List<Card> Cards;

        public int Count => Cards.Count;
        public Deck() {
            ResetDeck();
        }

        public void ResetDeck() {
            Cards = new List<Card>();
            foreach (Rank rank in Enum.GetValues<Rank>()) {
                foreach (Suit suit in Enum.GetValues<Suit>()) {
                    Cards.Add(new Card(suit, rank));
                }
            }
            Shuffle();
        }

        public void Shuffle() {
            for (int i=Cards.Count-1; i>0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (Cards[i], Cards[j]) = (Cards[j], Cards[i]);
            }
        }

        public Card Draw() {
            if (Cards.Count < 1) { throw new InvalidOperationException("Deck is empty"); }
            Card cardToDraw = Cards[Cards.Count - 1];
            Cards.RemoveAt(Cards.Count-1);
            return cardToDraw; 
        }

        public List<Card> DrawMultiple(int number)
        {
            if (Cards.Count < number) { throw new ArgumentOutOfRangeException($"You can't draw {number} cards. Only {Cards.Count} cards left in the deck"); }
            List<Card> cardsToDraw = new List<Card>();
            for (int i=1; i<=number; i++) {
                cardsToDraw.Add(Draw());
            }
            return cardsToDraw;
        }

    }
}