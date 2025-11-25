using Delivery.DBCon;
using Delivery.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
    /// Логика взаимодействия для CheckoutPage.xaml
    /// </summary>
    public partial class CheckoutPage : Page, INotifyPropertyChanged
    {
        private List<CartItem> _cartItems;

        public decimal TotalAmount
        {
            get
            {
                return _cartItems.Sum(item => item.TotalPrice);
            }
        }

        public CheckoutPage(List<CartItem> cartItems)
        {
            InitializeComponent();
            _cartItems = cartItems;
            DataContext = this;
            LoadData();
        }

        private void LoadData()
        {
            // Адреса пользователя
            var addresses = Connect.food.Addresses
                .Where(a => a.UserID == CurrentUser.UserID)
                .ToList();
            AddressComboBox.ItemsSource = addresses;

            // Способы оплаты
            var paymentMethods = Connect.food.PaymentMethods.ToList();
            PaymentMethodComboBox.ItemsSource = paymentMethods;

            // Товары в заказе
            OrderItemsList.ItemsSource = _cartItems;

            if (addresses.Any()) AddressComboBox.SelectedIndex = 0;
            if (paymentMethods.Any()) PaymentMethodComboBox.SelectedIndex = 0;
        }

        private void ConfirmOrder_Click(object sender, RoutedEventArgs e)
        {
            if (AddressComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите адрес доставки");
                return;
            }

            if (PaymentMethodComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите способ оплаты");
                return;
            }

            try
            {
                var selectedAddress = (Addresses)AddressComboBox.SelectedItem;
                var selectedPayment = (PaymentMethods)PaymentMethodComboBox.SelectedItem;

                // Создаем заказ
                var newOrder = new Orders
                {
                    CustomerID = CurrentUser.UserID,
                    OrderDate = System.DateTime.Now,
                    RequiredDeliveryDate = System.DateTime.Now.AddHours(2),
                    DeliveryAddressID = selectedAddress.AddressID,
                    OrderStatusID = 1,
                    PaymentMethodID = selectedPayment.PaymentMethodID,
                    PaymentStatusID = 1,
                    TotalAmount = TotalAmount
                };

                Connect.food.Orders.Add(newOrder);
                Connect.food.SaveChanges();

                // Добавляем товары в заказ
                foreach (var item in _cartItems)
                {
                    var orderDetail = new OrderDetails
                    {
                        OrderID = newOrder.OrderID,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    };
                    Connect.food.OrderDetails.Add(orderDetail);
                }

                Connect.food.SaveChanges();

                MessageBox.Show("Заказ #" + newOrder.OrderID + " успешно оформлен!\nСумма: " + TotalAmount + " руб.");

                // Возвращаемся к каталогу
                NavigationService.Navigate(new CatalogPage());
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка при оформлении заказа: " + ex.Message);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
