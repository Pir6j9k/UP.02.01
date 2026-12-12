using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP02
{

    public partial class Order
    {
        public string Article => string.Join(",", OrderItems.Select(oi => $"{oi.Product.Article}, {oi.Quantity}"));
    }
}
        
