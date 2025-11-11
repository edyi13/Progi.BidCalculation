using Progi.BidCalculation.Domain.Entities;

namespace Progi.BidCalculation.Dto
{
    public class PriceCalculationRequestDto
    {
        public decimal BasePrice { get; set; }

        public VehicleType VehicleType { get; set; }
    }
}
