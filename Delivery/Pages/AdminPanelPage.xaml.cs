using Delivery.DBCon;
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

namespace Delivery.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminPanelPage.xaml
    /// </summary>
    public partial class AdminPanelPage : Page
    {
        public AdminPanelPage()
        {
            InitializeComponent();
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                int usersCount = Connect.food.Users.Count();
                int ordersCount = Connect.food.Orders.Count();
                int productsCount = Connect.food.Products.Count();
                decimal totalRevenue = Connect.food.Orders.Sum(o => o.TotalAmount);

                UsersCountText.Text = $"Пользователей: {usersCount}";
                OrdersCountText.Text = $"Заказов: {ordersCount}";
                ProductsCountText.Text = $"Товаров: {productsCount}";
                RevenueText.Text = $"Выручка: {totalRevenue} руб";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}");
            }
        }

        private void ManageUsers_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UsersManagementPage());
        }

        private void ManageProducts_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsManagementPage());
        }

        private void ViewAllOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersManagementPage());
        }

        private void Analytics_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AnalyticsPage());
        }

        private void SystemSettings_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Настройки системы - в разработке");
        }
    }
}
