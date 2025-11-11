using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progi.BidCalculation.Dto
{
    public class PriceBreakdownDto
    {
        public decimal BasePrice { get; set; }
        public string VehicleType { get; set; } = "";
        public IReadOnlyList<FeeDto> Fees { get; set; } = new List<FeeDto>();
        public decimal FeesTotal { get; set; }
        public decimal Total { get; set; }
    }
}
