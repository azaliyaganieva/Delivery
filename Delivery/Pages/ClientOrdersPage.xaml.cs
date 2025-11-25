using Delivery.DBCon;
using Delivery.Models;
using Delivery.Pages;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Delivery.Pages
{
    public partial class ClientOrdersPage : Page
    {
        public ClientOrdersPage()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            var orders = Connect.food.Orders
                .Where(o => o.CustomerID == CurrentUser.UserID)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderID,
                    o.OrderDate,
                    o.TotalAmount,
                    StatusName = o.OrderStatuses.StatusName
                })
                .ToList();

            OrdersList.ItemsSource = orders;
        }

        private void ViewOrderDetails_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int orderId = (int)button.Tag;
            MessageBox.Show($"Детали заказа #{orderId}");
        }

        private void TrackOrder_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int orderId = (int)button.Tag;

            var trackingPage = new OrderTrackingPage();
            NavigationService.Navigate(trackingPage);
        }

        private void AddReview_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int orderId = (int)button.Tag;

            var reviewPage = new AddReviewPage();
            NavigationService.Navigate(reviewPage);
        }
    }
}