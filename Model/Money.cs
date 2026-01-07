using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public struct Money
    {
        public decimal Amount { get; }
        public string Currency { get; }
        public Money(decimal amount, string currency = "USD")
        {
            Amount = amount;
            Currency = currency;
        }
    }
}
