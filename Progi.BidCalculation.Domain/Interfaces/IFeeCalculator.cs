using Progi.BidCalculation.Domain.Common;
using Progi.BidCalculation.Domain.Entities;

namespace Progi.BidCalculation.Domain.Interfaces
{
    public interface IFeeCalculator
    {
        // returns (fees, fees subtotal, total)
        (IReadOnlyList<Fee> Fees, Money FeesSubtotal, Money Total)
            Calculate(VehicleType vehicleType, Money basePrice);
    }
}
