using Progi.BidCalculation.Domain.Common;
using Progi.BidCalculation.Domain.Entities;
using Progi.BidCalculation.Domain.Interfaces;

namespace Progi.BidCalculation.Domain.Services
{
    public class StorageFeeRule : IFeeRule
    {
        public string Name => "Storage fee";

        public Fee CalculateFee(VehicleType _, Money __)
        {
            // returns a flat fee of 100
            return new Fee(Name, new Money(100m));
        }
    }
}
