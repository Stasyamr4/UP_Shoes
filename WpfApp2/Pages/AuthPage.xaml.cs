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

namespace WpfApp2.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        User user = new User();
        public AuthPage()
        {
            InitializeComponent();
        }

        private void GuestAuthButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CatalogPage());
        }

        private void AuthButton_Click(object sender, RoutedEventArgs e)
        {
            if (Auth(LoginBox.Text, PasswordEnterBox.Password))
            {
                MessageBox.Show("Добро пожаловать", "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);
                if (user != null)
                {
                    NavigationService.Navigate(new CatalogPage(user));
                }
            }
        }
        public bool Auth(string login, string password)
        {
            if (String.IsNullOrWhiteSpace(login) || String.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка входа с пустыми полями", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            try
            {
                var busy = Core.Context.User.FirstOrDefault(u => u.Login == login);
                if (busy == null || busy.Login != login)
                {
                    MessageBox.Show("Такого пользователя нет в системе", "Проверьте правильность логина", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                if (busy.Password != password)
                {
                    MessageBox.Show("Пароли не совпадают", "Проверьте правильность данных", MessageBoxButton.OK, MessageBoxImage.Error);

                }
                user = busy;
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обращения к базе данных {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;

            }
        }
    }
}
