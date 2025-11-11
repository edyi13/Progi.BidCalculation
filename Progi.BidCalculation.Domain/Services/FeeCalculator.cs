using Progi.BidCalculation.Domain.Common;
using Progi.BidCalculation.Domain.Entities;
using Progi.BidCalculation.Domain.Interfaces;

namespace Progi.BidCalculation.Domain.Services
{
    public class FeeCalculator : IFeeCalculator
    {
        private readonly List<IFeeRule> _rules;

        public FeeCalculator(IEnumerable<IFeeRule> rules)
        {
            _rules = rules.ToList();
        }

        public (IReadOnlyList<Fee> Fees, Money FeesSubtotal, Money Total)
            Calculate(VehicleType type, Money basePrice)
        {
            // apply each rule to calculate fees
            var fees = _rules.Select(r => r.CalculateFee(type, basePrice)).ToList();

            // sum up the fees
            var subtotal = fees.Aggregate(new Money(0m), (acc, f) => acc + f.Amount).Round();

            var total = (basePrice + subtotal).Round();

            return (fees, subtotal, total);
        }
    }
}
