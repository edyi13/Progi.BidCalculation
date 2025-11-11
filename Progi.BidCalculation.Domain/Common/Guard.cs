using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progi.BidCalculation.Domain.Common
{
    public static class Guard
    {
        public static void AgainstNegative(decimal value, string name)
        {
            if (value < 0) throw new ArgumentOutOfRangeException(name, "Must be >= 0");
        }
    }
}
