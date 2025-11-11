using FluentValidation;
using Progi.BidCalculation.Domain.Entities;
using Progi.BidCalculation.Dto;

namespace Progi.BidCalculation.Api.Validators
{
    public class RequestValidator : AbstractValidator<PriceCalculationRequestDto>
    {
        public RequestValidator()
        {
            RuleFor(x => x.BasePrice)
                .GreaterThanOrEqualTo(0)
                .WithMessage("BasePrice must be greater than or equal to 0");

            RuleFor(x => x.VehicleType)
                .Must(v => Enum.IsDefined(typeof(VehicleType), v))
                .WithMessage("VehicleType must be Common (0) or Luxury (1)");
        }
    }
}
