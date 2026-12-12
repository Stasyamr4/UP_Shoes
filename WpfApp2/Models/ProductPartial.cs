using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp2
{
    public partial class Product
    {
        public string ProducerName
        {
            get
            {
                return Producer?.Name;
            }
        }
        public string SupplierName
        {
            get
            {
                return Supplier?.Name;
            }
        }
        public string CategoryName
        {
            get
            {
                return Category?.Name;
            }
        }
        public int Quantity
        {
            get
            {
                return ProductSize.Count;
            }
        }
        public bool HasBigDiscount
        {
            get
            {
                return Discount > 15;
            }
        }
        public bool HasDiscount
        {
            get
            {
                return Discount > 0;
            }
        }
        public string TotalPrice
        {
            get
            {
                if (Discount > 0)
                {
                    var newPrice = Price - (Price * ((decimal)Discount / 100));
                    return newPrice.ToString();
                }
                return string.Empty;
            }
        }
    }
}
