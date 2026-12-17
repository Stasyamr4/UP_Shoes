using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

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
        public int Count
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
             public BitmapImage ProductImage
                {
            get
            {
                if (!String.IsNullOrWhiteSpace(Image))
                {
                    string cleanPath = Image.TrimStart('/', '\\');
                    string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, cleanPath);

                    if (File.Exists(imagePath))
                    {
                        BitmapImage image = new BitmapImage();
                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.UriSource = new Uri(imagePath);
                        image.EndInit();

                        return image;
                    }
                    try
                    {
                        return new BitmapImage(new Uri($"pack://application:,,,/Images/{cleanPath.Replace('\\', '/')}"));
                    }
                    catch { }
                }
                return new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
            }
        }
        public bool IsOutOfStock
        {
            get
            {
                return Count == 0;
            }
        }
    }
    
}
