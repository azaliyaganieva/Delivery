using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using Delivery.DBCon;
using Delivery.Models;

namespace Delivery.Pages
{
    public partial class CartPage : Page, INotifyPropertyChanged
    {
        private ObservableCollection<CartItem> _cartItems = new ObservableCollection<CartItem>();

        public ObservableCollection<CartItem> CartItems
        {
            get => _cartItems;
            set
            {
                _cartItems = value;
                OnPropertyChanged();
            }
        }

        public decimal TotalAmount
        {
            get => CartService.GetTotalAmount();
        }

        public CartPage()
        {
            InitializeComponent();
            Loaded += CartPage_Loaded;
            Unloaded += CartPage_Unloaded;
            DataContext = this;
        }

        private void CartPage_Loaded(object sender, RoutedEventArgs e)
        {
            // Подписываемся на изменение корзины
            CartService.CartChanged += CartService_CartChanged;
            LoadCartItems();
        }

        private void CartPage_Unloaded(object sender, RoutedEventArgs e)
        {
            // Отписываемся при закрытии страницы
            CartService.CartChanged -= CartService_CartChanged;
        }

        private void CartService_CartChanged()
        {
            // Обновляем корзину при любом изменении
            Dispatcher.Invoke(() =>
            {
                LoadCartItems();
            });
        }

        private void LoadCartItems()
        {
            try
            {
                // Загружаем товары из сервиса корзины
                var items = CartService.GetCartItems();

                // Очищаем и заполняем коллекцию
                CartItems.Clear();
                foreach (var item in items)
                {
                    CartItems.Add(item);
                }

                // Обновляем видимость
                if (CartItems.Any())
                {
                    CartItemsList.Visibility = Visibility.Visible;
                    EmptyCartText.Visibility = Visibility.Collapsed;
                }
                else
                {
                    CartItemsList.Visibility = Visibility.Collapsed;
                    EmptyCartText.Visibility = Visibility.Visible;
                }

                // Обновляем привязки
                OnPropertyChanged(nameof(TotalAmount));
                CartItemsList.ItemsSource = CartItems;

                // Принудительно обновляем отображение
                CartItemsList.Items.Refresh();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки корзины: {ex.Message}");
            }
        }

        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int productId = (int)button.Tag;

            var item = CartItems.FirstOrDefault(i => i.ProductID == productId);
            if (item != null)
            {
                CartService.UpdateQuantity(productId, item.Quantity + 1);
                // LoadCartItems() вызовется автоматически через событие CartChanged
            }
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int productId = (int)button.Tag;

            var item = CartItems.FirstOrDefault(i => i.ProductID == productId);
            if (item != null && item.Quantity > 1)
            {
                CartService.UpdateQuantity(productId, item.Quantity - 1);
                // LoadCartItems() вызовется автоматически через событие CartChanged
            }
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int productId = (int)button.Tag;

            CartService.RemoveFromCart(productId);
            // LoadCartItems() вызовется автоматически через событие CartChanged
        }

        private void ClearCart_Click(object sender, RoutedEventArgs e)
        {
            if (!CartItems.Any()) return;

            var result = MessageBox.Show("Очистить всю корзину?", "Подтверждение",
                                        MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                CartService.ClearCart();
                // LoadCartItems() вызовется автоматически через событие CartChanged
                MessageBox.Show("Корзина очищена");
            }
        }

        private void ContinueShopping_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CatalogPage());
        }

        private void CheckoutButton_Click(object sender, RoutedEventArgs e)
        {
            if (CartItems.Any())
            {
                var checkoutPage = new CheckoutPage(CartItems.ToList());
                NavigationService.Navigate(checkoutPage);
            }
            else
            {
                MessageBox.Show("Корзина пуста. Добавьте товары из каталога.");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}