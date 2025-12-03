using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XMLcamt054
{
    public class BankTransactionItem
    {
        public double Amount { get; set; }

        public string Currency { get; set; }

        public double CurrencyRate { get; set; }

        public string Description { get; set; }

        public string PaymentType { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
