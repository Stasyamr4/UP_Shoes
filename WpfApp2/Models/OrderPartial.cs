using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp2
{
    public partial class Order
    {
        public string StatusName
        {
            get
            {
                return Status?.Name;
            }
        }
        public string PickUpPointName
        {
            get
            {
                return PickupPoint?.Name;
            }
        }
        public string OrderArticle
        {
            get
            {
                if (ProductOrder == null || !ProductOrder.Any())
                {
                    return string.Empty;
                }
                return string.Join(", ", ProductOrder.Select(op => $"{op.Product?.Article}, {op.Count}"));
            }
        }
    }
}
