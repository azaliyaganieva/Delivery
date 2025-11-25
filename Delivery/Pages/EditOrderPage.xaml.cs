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
    /// Логика взаимодействия для EditOrderPage.xaml
    /// </summary>
    public partial class EditOrderPage : Page
    {
        private int _orderId;
        private Orders _currentOrder;

        public EditOrderPage(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            LoadOrderData();
        }

        private void LoadOrderData()
        {
            _currentOrder = Connect.food.Orders
                .Include("OrderStatuses")
                .FirstOrDefault(o => o.OrderID == _orderId);

            if (_currentOrder != null)
            {
                OrderInfoText.Text = $"Заказ #{_currentOrder.OrderID} от {_currentOrder.OrderDate:dd.MM.yyyy HH:mm}";
                OrderStatusText.Text = $"Текущий статус: {_currentOrder.OrderStatuses.StatusName}";

                // Загружаем товары заказа
                var orderItems = Connect.food.OrderDetails
                    .Include("Products")
                    .Where(od => od.OrderID == _orderId)
                    .Select(od => new
                    {
                        od.OrderDetailID,
                        od.Products.ProductName,
                        od.Quantity,
                        od.UnitPrice
                    })
                    .ToList();
                OrderItemsList.ItemsSource = orderItems;

                // Загружаем доступные товары
                var availableProducts = Connect.food.Products
                    .Where(p => p.IsActive == true && p.UnitsInStock > 0)
                    .ToList();
                AvailableProducts.ItemsSource = availableProducts;

                // Устанавливаем текущее время доставки
                NewDeliveryDate.SelectedDate = _currentOrder.RequiredDeliveryDate;
                NewDeliveryTime.SelectedIndex = 2;
            }
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int detailId = (int)button.Tag;

            var orderDetail = Connect.food.OrderDetails.Find(detailId);
            if (orderDetail != null && orderDetail.Quantity > 1)
            {
                orderDetail.Quantity--;
                Connect.food.SaveChanges();
                LoadOrderData();
            }
        }

        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int detailId = (int)button.Tag;

            var orderDetail = Connect.food.OrderDetails.Find(detailId);
            if (orderDetail != null)
            {
                orderDetail.Quantity++;
                Connect.food.SaveChanges();
                LoadOrderData();
            }
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int detailId = (int)button.Tag;

            var result = MessageBox.Show("Удалить товар из заказа?", "Подтверждение", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                var orderDetail = Connect.food.OrderDetails.Find(detailId);
                if (orderDetail != null)
                {
                    Connect.food.OrderDetails.Remove(orderDetail);
                    Connect.food.SaveChanges();
                    LoadOrderData();
                }
            }
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (AvailableProducts.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар");
                return;
            }

            if (!int.TryParse(AddQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество");
                return;
            }

            var selectedProduct = (Products)AvailableProducts.SelectedItem;

            // Проверяем нет ли уже этого товара в заказе
            var existingItem = Connect.food.OrderDetails
                .FirstOrDefault(od => od.OrderID == _orderId && od.ProductID == selectedProduct.ProductID);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                var newOrderDetail = new OrderDetails
                {
                    OrderID = _orderId,
                    ProductID = selectedProduct.ProductID,
                    Quantity = quantity,
                    UnitPrice = selectedProduct.UnitPrice
                };
                Connect.food.OrderDetails.Add(newOrderDetail);
            }

            Connect.food.SaveChanges();
            LoadOrderData();
            MessageBox.Show("Товар добавлен в заказ");
        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            if (_currentOrder != null && _currentOrder.OrderStatusID == 1) // Только если заказ в обработке
            {
                // Обновляем время доставки
                if (NewDeliveryDate.SelectedDate != null)
                {
                    _currentOrder.RequiredDeliveryDate = NewDeliveryDate.SelectedDate.Value;
                }

                // Пересчитываем сумму заказа
                var orderDetails = Connect.food.OrderDetails.Where(od => od.OrderID == _orderId).ToList();
                _currentOrder.TotalAmount = orderDetails.Sum(od => od.Quantity * od.UnitPrice);

                Connect.food.SaveChanges();
                MessageBox.Show("Изменения сохранены!");
                NavigationService.GoBack();
            }
            else
            {
                MessageBox.Show("Редактирование возможно только для заказов в статусе 'Обработка'");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
