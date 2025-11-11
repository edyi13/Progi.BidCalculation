using Progi.BidCalculation.Domain.Common;
using Progi.BidCalculation.Domain.Entities;
using Progi.BidCalculation.Domain.Interfaces;

namespace Progi.BidCalculation.Domain.Services
{
    public class BasicBuyerFeeRule : IFeeRule
    {
        // rule name
        public string Name => "Basic buyer fee";

        public Fee CalculateFee(VehicleType type, Money basePrice)
        {
            // calculate 10% of base price
            var percentage = basePrice.Amount * 0.10m;

            // setting the min and max based on vehicle type
            var (min, max) = type == VehicleType.Common ? (10m, 50m) : (25m, 200m);

            // setting the range limits
            var fee = Math.Clamp(percentage, min, max);

            // returns the fee line rounded
            return new Fee(Name, new Money(fee).Round());
        }
    }
}
