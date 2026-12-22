namespace Homework_12_Interface_Static_Extension
{
    public abstract class Card
    {
        public int Id { get; }
        public decimal Balance { get; set; }
        public decimal Bonus { get; set; }
        private string cardNumber;
        public string CardNumber
        {
            get { return cardNumber; }
            set
            {
                if (value.Length == 16)
                {
                    cardNumber = value;
                }
                else
                {
                    Console.WriteLine("Xeta: kart nomresi 16 reqemden ibaret olmalidi");
                }
            }
        }
        public Card(int id, string cardNumber, decimal balance)
        {
            Id = id;
            CardNumber = cardNumber;
            Balance = balance;
        }
        public abstract bool WithDraw(decimal amount);
    }
    public sealed class DebitCard : Card
    {
        public DebitCard(int id, string cardNumber, decimal balance)
            : base(id, cardNumber, balance)
        {
        }
        public override bool WithDraw(decimal amount)
        {
            if (amount > Balance)
            {
                return false;
            }
            Balance -= amount;
            return true;
        }
        public override string ToString()
        {
            return "Debit kart | Id: " + Id + " | Nomre: " + CardNumber + " | Balans: " + Balance + " | Bonus: " + Bonus;
        }
    }
    public sealed class CreditCard : Card
    {
        private decimal limit;
        public decimal Limit
        {
            get { return limit; }
            set
            {
                if (value > 0)
                {
                    limit = value;
                }
                else
                {
                    Console.WriteLine("Xeta: limit musbet olmalidir!");
                }
            }
        }
        public CreditCard(int id, string cardNumber, decimal balance, decimal limit)
            : base(id, cardNumber, balance)
        {
            Limit = limit;
        }
        public override bool WithDraw(decimal amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                return true;
            }
            decimal missing = amount - Balance;
            if (missing <= Limit)
            {
                Balance = 0;
                Limit -= missing;
                return true;
            }
            return false;
        }
        public override string ToString()
        {
            return "Kredit kart | Id: " + Id + " | Nomre: " + CardNumber + " | Balans: " + Balance + " | Limit: " + Limit + " | Bonus: " + Bonus;
        }
    }
    public interface ICardService
    {
        void AddCard(Card card);
        Card GetCardByNumber(string cardNumber);
    }
    public class CardService : ICardService
    {
        private static Card[] cards = new Card[100];
        public void AddCard(Card card)
        {
            for (int i = 0; i < cards.Length; i++)
            {
                if (cards[i] == null)
                {
                    cards[i] = card;
                    return;
                }
                if (cards[i].CardNumber == card.CardNumber)
                {
                    Console.WriteLine("Xeta: bu kart nomresi artiq movcuddur");
                    return;
                }
            }
        }
        public Card GetCardByNumber(string cardNumber)
        {
            for (int i = 0; i < cards.Length; i++)
            {
                if (cards[i] != null && cards[i].CardNumber == cardNumber)
                {
                    return cards[i];
                }
            }
            return null;
        }
    }
}