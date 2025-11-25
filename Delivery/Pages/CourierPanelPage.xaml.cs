using Delivery.DBCon;
using Delivery.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    /// Логика взаимодействия для CourierPanelPage.xaml
    /// </summary>
    public partial class CourierPanelPage : Page
    {
        public CourierPanelPage()
        {
            InitializeComponent();
            LoadDeliveries();
            UpdateStatistics();
        }

        private void LoadDeliveries()
        {
            try
            {
                var orders = Connect.food.Orders
                    .Where(o => o.CourierID == CurrentUser.UserID || o.CourierID == null)
                    .Select(o => new
                    {
                        o.OrderID,
                        o.TotalAmount,
                        Address = o.Addresses.AddressLine1,
                        StatusName = o.OrderStatuses.StatusName,
                        CustomerName = o.Users.FirstName + " " + o.Users.LastName,
                        o.CourierID,
                        CanTake = o.CourierID == null
                    })
                    .ToList();

                DeliveriesList.ItemsSource = orders;

                // Показываем сообщение если заказов нет
                NoOrdersText.Visibility = orders.Any() ? Visibility.Collapsed : Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}");
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                int activeOrders = Connect.food.Orders
                    .Count(o => o.CourierID == CurrentUser.UserID &&
                               (o.OrderStatusID == 2 || o.OrderStatusID == 3));

                int availableOrders = Connect.food.Orders
                    .Count(o => o.CourierID == null && o.OrderStatusID == 1);

                int deliveredOrders = Connect.food.Orders
                    .Count(o => o.CourierID == CurrentUser.UserID && o.OrderStatusID == 4);

                ActiveOrdersText.Text = $"Активные: {activeOrders}";
                AvailableOrdersText.Text = $"Доступные: {availableOrders}";
                DeliveredOrdersText.Text = $"Доставлено: {deliveredOrders}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}");
            }
        }

        private void TakeOrder_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int orderId = (int)button.Tag;

            try
            {
                var order = Connect.food.Orders.Find(orderId);
                if (order != null && order.CourierID == null)
                {
                    order.CourierID = CurrentUser.UserID;
                    order.OrderStatusID = 2; // Меняем статус на "Готовится"

                    Connect.food.SaveChanges();

                    MessageBox.Show($"Заказ #{orderId} взят в работу!");

                    LoadDeliveries();
                    UpdateStatistics();
                }
                else
                {
                    MessageBox.Show("Этот заказ уже взят другим курьером");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при взятии заказа: {ex.Message}");
            }
        }
    }
}
