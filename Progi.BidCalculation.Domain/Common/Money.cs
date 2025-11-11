using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progi.BidCalculation.Domain.Common
{
    public class Money
    {
        public decimal Amount { get; private set; }
                
        public Money(decimal amount)
        {
            //validatiing non-negative amounts
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));
            Amount = amount;
        }

        // rounding to 2 decimal places by default
        public Money Round(int digits = 2) =>
            new(Math.Round(Amount, digits, MidpointRounding.ToEven));

        // sum of two Money instances
        public static Money operator +(Money a, Money b) => new(a.Amount + b.Amount);

        // multiplication of Money by a decimal
        public static Money operator *(Money a, decimal b) => new(a.Amount * b);
    }
}
