namespace Homework_12_Interface_Static_Extension.Extensions
{
    public static class CardExtensions
    {
        public static string MaskCardNumber(this Card card)
        {
            string first = card.CardNumber.Substring(0, 4);
            string last = card.CardNumber.Substring(12, 4);
            return first + " **** **** " + last;
        }
              public static bool ExpenseWithBonus(this Card card, decimal amount)
        { 
            if (!card.WithDraw(amount))
            {
                return false;
            }
            card.Bonus += amount * 0.02m;
            return true;
        }
    }
}
