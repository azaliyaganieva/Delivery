using Delivery.DBCon;
using Delivery.Models;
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

namespace Delivery.Pages
{
    /// <summary>
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        private static List<CartItem> _cartItems = new List<CartItem>();
        public static List<CartItem> CartItems
        {
            get { return _cartItems; }
        }

        public CatalogPage()
        {
            InitializeComponent();
            LoadProducts();

            // Показываем/скрываем поиск для менеджера
            if (CurrentUser.RoleID == 3) // Менеджер
            {
                ManagerPanel.Visibility = Visibility.Visible;
            }
            else
            {
                ManagerPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadProducts()
        {
            var productsQuery = Connect.food.Products.AsQueryable();

            // Применяем фильтры для менеджера
            if (CurrentUser.RoleID == 3)
            {
                // Фильтр по поиску
                if (!string.IsNullOrWhiteSpace(SearchTextBox?.Text))
                {
                    string searchText = SearchTextBox.Text.ToLower();
                    productsQuery = productsQuery.Where(p =>
                        p.ProductName.ToLower().Contains(searchText) ||
                        (p.Description != null && p.Description.ToLower().Contains(searchText)));
                }

                // Фильтр по активности
                if (ShowInactiveCheckBox?.IsChecked != true)
                {
                    productsQuery = productsQuery.Where(p => p.IsActive == true);
                }
            }
            else
            {
                // Для клиентов показываем только активные товары
                productsQuery = productsQuery.Where(p => p.IsActive == true);
            }

            var products = productsQuery
                .Select(p => new ProductViewModel
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    Description = p.Description,
                    UnitPrice = p.UnitPrice,
                    UnitsInStock = p.UnitsInStock,
                    IsActive = p.IsActive,
                    IsManagerVisible = CurrentUser.RoleID == 3 ? "Visible" : "Collapsed",
                    IsClientVisible = CurrentUser.RoleID == 1 ? "Visible" : "Collapsed"
                })
                .ToList();

            ProductsList.ItemsSource = products;
        }

        // Обработчики поиска для менеджера
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (CurrentUser.RoleID == 3)
            {
                LoadProducts();
            }
        }

        private void ShowInactiveCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.RoleID == 3)
            {
                LoadProducts();
            }
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int productId = (int)button.Tag;

            var product = Connect.food.Products.FirstOrDefault(p => p.ProductID == productId);
            if (product != null && product.IsActive == true)
            {
                // Проверяем, есть ли уже товар в корзине
                var existingItem = CartService.GetCartItems().FirstOrDefault(item => item.ProductID == productId);
                if (existingItem != null)
                {
                    // Увеличиваем количество существующего товара
                    CartService.UpdateQuantity(productId, existingItem.Quantity + 1);
                }
                else
                {
                    // Добавляем новый товар
                    var cartItem = new CartItem
                    {
                        ProductID = product.ProductID,
                        ProductName = product.ProductName,
                        UnitPrice = product.UnitPrice,
                        Quantity = 1
                    };
                    CartService.AddToCart(cartItem);
                }

                // ОБНОВЛЯЕМ ОТОБРАЖЕНИЕ КОРЗИНЫ В РЕАЛЬНОМ ВРЕМЕНИ
                UpdateCartDisplay();

                MessageBox.Show($"Товар \"{product.ProductName}\" добавлен в корзину!\nВсего в корзине: {CartService.GetTotalItems()} товаров");
            }
            else
            {
                MessageBox.Show("Этот товар недоступен для заказа");
            }
        }

        // Новый метод для обновления отображения корзины
        private void UpdateCartDisplay()
        {
            // Получаем текущее количество товаров в корзине
            int totalItems = CartService.GetTotalItems();

            // Можно добавить отображение количества товаров в корзине в интерфейсе
            // Например, в заголовке или отдельном TextBlock
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                // Обновляем заголовок окна с количеством товаров
                mainWindow.Title = $"Система доставки продуктов (В корзине: {totalItems})";
            }
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.RoleID != 3)
            {
                MessageBox.Show("У вас нет прав для редактирования товаров");
                return;
            }

            var button = (Button)sender;
            int productId = (int)button.Tag;

            var product = Connect.food.Products.FirstOrDefault(p => p.ProductID == productId);
            if (product != null)
            {
                var editWindow = new EditProductWindow(product);
                if (editWindow.ShowDialog() == true)
                {
                    Connect.food.SaveChanges();
                    LoadProducts();
                    MessageBox.Show("Товар обновлен!");
                }
            }
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.RoleID != 3)
            {
                MessageBox.Show("У вас нет прав для удаления товаров");
                return;
            }

            var button = (Button)sender;
            int productId = (int)button.Tag;

            var result = MessageBox.Show("Вы уверены, что хотите удалить этот товар?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                var product = Connect.food.Products.FirstOrDefault(p => p.ProductID == productId);
                if (product != null)
                {
                    product.IsActive = false;
                    Connect.food.SaveChanges();
                    LoadProducts();
                    MessageBox.Show("Товар удален!");
                }
            }
        }

        public class ProductViewModel
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public string Description { get; set; }
            public decimal UnitPrice { get; set; }
            public int UnitsInStock { get; set; }
            public bool IsActive { get; set; }
            public string IsManagerVisible { get; set; }
            public string IsClientVisible { get; set; }
        }
    }
}
