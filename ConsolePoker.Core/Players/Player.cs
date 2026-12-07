using ConsolePoker.Core.Game;

namespace ConsolePoker.Core.Player {
    public class Player
    {
        public List<Card> Hand { get; set; }

        public Player(List<Card> Hand){

        }

        public void AddCard(Card card)
        {
            Hand.Add(card);
        }
        public void RemoveCard(Card card)
        {
            Hand.Remove(card);
        }
        public void ShowCurrentHand()
        {
            foreach (Card cardFromHand in Hand)
            {
                // cardFromHand.PrintCard();
            }
        }
    }
}