using Progi.BidCalculation.Domain.Common;
using Progi.BidCalculation.Domain.Entities;
using Progi.BidCalculation.Domain.Interfaces;

namespace Progi.BidCalculation.Domain.Services
{
    public class SellerSpecialFeeRule : IFeeRule
    {
        public string Name => "Seller special fee";

        public Fee CalculateFee(VehicleType type, Money basePrice)
        {
            // if the vehicle is common, the rate is 2%, otherwise 4%
            var rate = (type == VehicleType.Common) ? 0.02m : 0.04m;

            var fee = basePrice.Amount * rate;

            return new Fee(Name, new Money(fee).Round());
        }
    }
}
