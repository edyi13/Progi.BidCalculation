using Progi.BidCalculation.Domain.Common;
using Progi.BidCalculation.Domain.Entities;
using Progi.BidCalculation.Domain.Interfaces;

namespace Progi.BidCalculation.Domain.Services
{
    public class AssociationFeeRule : IFeeRule
    {
        public string Name => "Association fee";

        public Fee CalculateFee(VehicleType _, Money basePrice)
        {
            var price = basePrice.Amount;

            // sets the fee based on the price brackets
            decimal fee = price <= 500m ? 5m
                       : price <= 1000m ? 10m
                       : price <= 3000m ? 15m
                       : 20m;

            return new Fee(Name, new Money(fee));
        }
    }
}
