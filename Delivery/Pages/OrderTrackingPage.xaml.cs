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
    /// Логика взаимодействия для OrderTrackingPage.xaml
    /// </summary>
    public partial class OrderTrackingPage : Page
    {
        public OrderTrackingPage()
        {
            InitializeComponent();
            LoadOrderInfo();
        }

        private void LoadOrderInfo()
        {
            OrderInfoText.Text = "Заказ #12345";
            StatusText.Text = "Статус: В пути";
            CourierText.Text = "Курьер: Иван Петров";
            AddressText.Text = "Адрес: ул. Примерная, д. 10";
        }
    }
}
