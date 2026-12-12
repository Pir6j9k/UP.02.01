using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP02
{

    public partial class Purchase
    {
        public string Article => string.Join(",", PurchaseItems.Select(oi => $"{oi.Product.Article}, {oi.Quantity}"));
    }
}

