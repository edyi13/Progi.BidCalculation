using Progi.BidCalculation.Domain.Common;
using Progi.BidCalculation.Domain.Entities;

namespace Progi.BidCalculation.Domain.Interfaces
{
    public interface IFeeRule
    {
        string Name { get; }
        Fee CalculateFee(VehicleType type, Money basePrice);
    }
}
