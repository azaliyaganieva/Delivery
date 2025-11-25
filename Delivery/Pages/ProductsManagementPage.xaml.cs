using Delivery.DBCon;
using Delivery.Models;
using Delivery.Views;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Delivery.Pages
{
    public partial class ProductsManagementPage : Page
    {
        public ProductsManagementPage()
        {
            InitializeComponent();
            LoadCategories();
            LoadProductsSafe();
        }

        private void LoadProductsSafe()
        {
            try
            {
                // Простая загрузка без сложных запросов
                var allProducts = Connect.food.Products.ToList();

                // Создаем простой список для отображения
                var displayProducts = allProducts.Select(p => new ProductDisplayItem
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    Description = p.Description,
                    UnitPrice = p.UnitPrice,
                    UnitsInStock = p.UnitsInStock,
                    IsActive = p.IsActive,
                    CategoryID = p.CategoryID,
                    CategoryName = GetCategoryName(p.CategoryID)
                }).ToList();

                // Применяем фильтры
                var filteredProducts = displayProducts.AsQueryable();

                // Фильтр по поиску
                if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
                {
                    string searchText = SearchTextBox.Text.ToLower();
                    filteredProducts = filteredProducts.Where(p =>
                        p.ProductName.ToLower().Contains(searchText) ||
                        (p.Description != null && p.Description.ToLower().Contains(searchText)));
                }

                // Фильтр по категории
                if (CategoryFilterComboBox.SelectedItem != null)
                {
                    var selectedCategory = (ProductCategories)CategoryFilterComboBox.SelectedItem;
                    if (selectedCategory.CategoryID != 0)
                    {
                        filteredProducts = filteredProducts.Where(p => p.CategoryID == selectedCategory.CategoryID);
                    }
                }

                // Фильтр по активности
                if (ShowInactiveCheckBox.IsChecked != true)
                {
                    filteredProducts = filteredProducts.Where(p => p.IsActive == true);
                }

                ProductsGrid.ItemsSource = filteredProducts.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}\n\nПопробуйте перезапустить приложение.");
            }
        }

        private string GetCategoryName(int categoryId)
        {
            try
            {
                var category = Connect.food.ProductCategories.FirstOrDefault(c => c.CategoryID == categoryId);
                return category?.CategoryName ?? "Неизвестно";
            }
            catch
            {
                return "Ошибка";
            }
        }

        private void LoadCategories()
        {
            try
            {
                var categories = Connect.food.ProductCategories.ToList();
                categories.Insert(0, new ProductCategories { CategoryID = 0, CategoryName = "Все категории" });
                CategoryFilterComboBox.ItemsSource = categories;
                CategoryFilterComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}");
            }
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var addWindow = new AddProductWindow();
                if (addWindow.ShowDialog() == true)
                {
                    LoadProductsSafe();
                    MessageBox.Show("Товар добавлен!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении товара: {ex.Message}");
            }
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = (Button)sender;
                int productId = (int)button.Tag;

                var product = Connect.food.Products.FirstOrDefault(p => p.ProductID == productId);
                if (product != null)
                {
                    var editWindow = new EditProductWindow(product);
                    if (editWindow.ShowDialog() == true)
                    {
                        Connect.food.SaveChanges();
                        LoadProductsSafe();
                        MessageBox.Show("Товар обновлен!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании товара: {ex.Message}");
            }
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = (Button)sender;
                int productId = (int)button.Tag;

                var product = Connect.food.Products.FirstOrDefault(p => p.ProductID == productId);
                if (product != null)
                {
                    var result = MessageBox.Show(
                        $"Вы уверены, что хотите удалить товар \"{product.ProductName}\"?",
                        "Подтверждение удаления",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        product.IsActive = false;
                        Connect.food.SaveChanges();
                        LoadProductsSafe();
                        MessageBox.Show("Товар удален (деактивирован)!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении товара: {ex.Message}");
            }
        }

        private void ActivateProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = (Button)sender;
                int productId = (int)button.Tag;

                var product = Connect.food.Products.FirstOrDefault(p => p.ProductID == productId);
                if (product != null)
                {
                    product.IsActive = true;
                    Connect.food.SaveChanges();
                    LoadProductsSafe();
                    MessageBox.Show("Товар активирован!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при активации товара: {ex.Message}");
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadProductsSafe();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadProductsSafe();
        }

        private void CategoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadProductsSafe();
        }

        private void ShowInactiveCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            LoadProductsSafe();
        }
    }

    // Класс для безопасного отображения товаров
    public class ProductDisplayItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
        public bool IsActive { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
    }
}