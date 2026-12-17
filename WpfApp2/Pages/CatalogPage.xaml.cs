using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp2.Windows;

namespace WpfApp2.Pages
{
    /// <summary>
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        User user = null;
        List<Product> products = Core.Context.Product.ToList();
        public CatalogPage()
        {
            InitializeComponent();
            LoadData();
            UserNameBox.Text = "Гость";
        }

        public CatalogPage(User us)
        {
            InitializeComponent();
            user = us;
            LoadData();
        }
        private void LoadData()
        {
            ProductsList.ItemsSource = products;
            if (user != null)
            {
                this.DataContext = user;
                LogoutButton.Visibility = Visibility.Visible;
                if (user.RoleID == 1 || user.RoleID == 2)
                {
                    OrdersButton.Visibility = Visibility.Visible;
                    ToolsBorder.Visibility = Visibility.Visible;

                    CountSortCombo.SelectedIndex = 0;
                    LoadComboBoxes();
                    if (user.RoleID == 1)
                    {
                        AddProductButton.Visibility = Visibility.Visible;   
                    }
                }

            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?",
                "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                NavigationService.Navigate(new AuthPage());

            }

        }
        private void LoadComboBoxes()
        {
            var manuf = Core.Context.Producer?.ToList();
            manuf.Insert(0, new Producer { Name = "Все производители" });
            ProducerCombo.ItemsSource = manuf;
            ProducerCombo.SelectedIndex = 0;
        }

        
        private void UpdateProducts()
        {
            if (CountSortCombo == null ||ProducerCombo == null || FindBox == null)
            {
                return;
            }

            var prod = products.AsEnumerable();

            string findStr = FindBox.Text.Trim().ToLower();
            if (!String.IsNullOrWhiteSpace(findStr))
            {
                prod = prod.Where(p =>
                (p.Name ?? "").ToLower().Contains(findStr) || (p.ProducerName ?? "").ToLower().Contains(findStr) ||
                (p.Article ?? "").ToLower().Contains(findStr) || (p.Unit ?? "").ToLower().Contains(findStr) ||
                (p.SupplierName ?? "").ToLower().Contains(findStr) || (p.CategoryName ?? "").ToLower().Contains(findStr) ||
                (p.Description ?? "").ToLower().Contains(findStr)
                );
            }

            switch (CountSortCombo.SelectedIndex)
            {
                case 1:
                    prod = prod.OrderBy(r => r.Price);
                    break;
                case 2:
                    prod = prod.OrderByDescending(r => r.Price);
                    break;
            }

            if (ProducerCombo.SelectedItem is Producer selectedManufacturer && selectedManufacturer.ID != 0)
            {
                prod = prod.Where(r => r.ProducerID == selectedManufacturer.ID);
            }

            ProductsList.ItemsSource = prod.ToList();
        }

        private void FindBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void CountSortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void ProducerCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage(user));
        }

        private void ProductsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (user == null || user.RoleID != 1)
            {
                ProductsList.SelectedItem = null;
                return;
            }


            if (ProductsList.SelectedItem == null || !(ProductsList.SelectedItem is Product selectedProduct))
            {
                return;
            }

            ProductsList.SelectedItem = null;
            var editWindow = new ProductEditWindow(selectedProduct);
            if (editWindow.ShowDialog() == true)
            {
                RefreshProducts();
            }
        }
        private void RefreshProducts()
        {
            products = Core.Context.Product.ToList();
            UpdateProducts();
        }
        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            
            var addProdWindow = new ProductEditWindow();
            if (addProdWindow.ShowDialog() == true)
            {
                RefreshProducts();
            }
        }
    }
}
