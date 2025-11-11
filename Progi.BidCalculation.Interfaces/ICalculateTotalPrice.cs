using Progi.BidCalculation.Domain.Entities;
using Progi.BidCalculation.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progi.BidCalculation.Interfaces
{
    public interface ICalculateTotalPrice
    {
        // recives base price and vehicle type, returns detailed price breakdown
        PriceBreakdownDto Calculate(decimal basePrice, VehicleType vehicleType);
    }
}
