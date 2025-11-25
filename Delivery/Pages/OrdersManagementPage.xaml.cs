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
    /// Логика взаимодействия для OrdersManagementPage.xaml
    /// </summary>
    public partial class OrdersManagementPage : Page
    {
        public OrdersManagementPage()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            var orders = Connect.food.Orders
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderID,
                    o.OrderDate,
                    o.TotalAmount,
                    o.OrderStatuses,
                    CustomerName = o.Users.FirstName + " " + o.Users.LastName,
                    CourierName = o.Users1 != null ? o.Users1.FirstName + " " + o.Users1.LastName : "Не назначен",
                    DeliveryAddress = o.Addresses.AddressLine1
                })
                .ToList();

            OrdersGrid.ItemsSource = orders;
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadOrders();
            MessageBox.Show("Данные обновлены", "Обновление", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
