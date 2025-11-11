using Progi.BidCalculation.Domain.Common;

namespace Progi.BidCalculation.Domain.Entities
{
    public class Fee
    {
        public string Name { get; }

        public Money Amount { get; }

        public Fee(string name, Money amount)
        {
            Name = name;
            Amount = amount;
        }
    }
}
