using Delivery.Models;
using Delivery.Pages;
using Delivery.Views;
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

namespace Delivery
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string UserInfo => $"{CurrentUser.FirstName} ({CurrentUser.RoleName})";
        private CartPage _cartPage;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            ShowRoleMenu();

            // Открываем каталог по умолчанию для клиентов
            if (CurrentUser.RoleName == "Клиент" || CurrentUser.RoleName == "Client")
            {
                var catalogPage = new CatalogPage();
                MainFrame.Navigate(catalogPage);
            }
        }

        private void ShowRoleMenu()
        {
            ClientMenu.Visibility = Visibility.Collapsed;
            CourierMenu.Visibility = Visibility.Collapsed;
            ManagerMenu.Visibility = Visibility.Collapsed;
            AdminMenu.Visibility = Visibility.Collapsed;

            switch (CurrentUser.RoleName)
            {
                case "Client":
                case "Клиент":
                    ClientMenu.Visibility = Visibility.Visible;
                    break;
                case "Courier":
                case "Курьер":
                    CourierMenu.Visibility = Visibility.Visible;
                    break;
                case "Manager":
                case "Менеджер":
                    ManagerMenu.Visibility = Visibility.Visible;
                    break;
                case "Admin":
                case "Администратор":
                    AdminMenu.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        // Методы меню Клиента
        private void CatalogButton_Click(object sender, RoutedEventArgs e)
        {
            var catalogPage = new CatalogPage();
            MainFrame.Navigate(catalogPage);
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            if (_cartPage == null)
                _cartPage = new CartPage();

            MainFrame.Navigate(_cartPage);
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            var ordersPage = new ClientOrdersPage();
            MainFrame.Navigate(ordersPage);
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            var profilePage = new ClientProfilePage();
            MainFrame.Navigate(profilePage);
        }

        // Методы меню Курьера
        private void DeliveriesButton_Click(object sender, RoutedEventArgs e)
        {
            var courierPanel = new CourierPanelPage();
            MainFrame.Navigate(courierPanel);
        }

        // Методы меню Менеджера
        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            var productsPage = new ProductsManagementPage();
            MainFrame.Navigate(productsPage);
        }

        private void AllOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            var ordersPage = new OrdersManagementPage();
            MainFrame.Navigate(ordersPage);
        }

        private void AnalyticsButton_Click(object sender, RoutedEventArgs e)
        {
            var analyticsPage = new AnalyticsPage();
            MainFrame.Navigate(analyticsPage);
        }

        // Методы меню Администратора
        private void AdminPanelButton_Click(object sender, RoutedEventArgs e)
        {
            var adminPage = new AdminPanelPage();
            MainFrame.Navigate(adminPage);
        }

        private void UsersButton_Click(object sender, RoutedEventArgs e)
        {
            var usersPage = new UsersManagementPage();
            MainFrame.Navigate(usersPage);
        }
    }
}
