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
    /// Логика взаимодействия для AnalyticsPage.xaml
    /// </summary>
    public partial class AnalyticsPage : Page
    {
        public AnalyticsPage()
        {
            InitializeComponent();
            LoadAnalytics();
        }

        private void LoadAnalytics()
        {
            // Основная статистика
            int totalOrders = Connect.food.Orders.Count();

            // Простой способ без nullable
            decimal totalRevenue = Connect.food.Orders.Sum(o => o.TotalAmount);

            int activeUsers = Connect.food.Users.Count(u => u.IsActive == true);

            TotalOrdersText.Text = "Всего заказов: " + totalOrders;
            TotalRevenueText.Text = "Общая выручка: " + totalRevenue + " руб.";
            ActiveUsersText.Text = "Активных пользователей: " + activeUsers;
        }
    }
}
