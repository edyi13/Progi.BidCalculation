using Progi.BidCalculation.Domain.Common;
using Progi.BidCalculation.Domain.Entities;
using Progi.BidCalculation.Domain.Interfaces;
using Progi.BidCalculation.Dto;
using Progi.BidCalculation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progi.BidCalculation.UseCases
{
    public class CalculateTotalPrice : ICalculateTotalPrice
    {
        private readonly IFeeCalculator _calculator;

        public CalculateTotalPrice(IFeeCalculator calculator)
        {
            _calculator = calculator;
        }

        public PriceBreakdownDto Calculate(decimal basePrice, VehicleType vehicleType)
        {
            // calls the domain service to calculate fees and totals
            var (fees, feesSubtotal, total) = _calculator.Calculate(vehicleType, new Money(basePrice));

            // converts domain fee lines to DTOs
            var dtoFees = fees.Select(f => new FeeDto
            {
                Name = f.Name,
                Amount = f.Amount.Amount
            }).ToList();

            return new PriceBreakdownDto
            {
                BasePrice = basePrice,
                VehicleType = vehicleType.ToString(),
                Fees = dtoFees,
                FeesTotal = feesSubtotal.Amount,
                Total = total.Amount
            };
        }
    }
}
