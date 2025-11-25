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
using System.Windows.Shapes;

namespace Delivery.Views
{
    /// <summary>
    /// Логика взаимодействия для EditProductWindow.xaml
    /// </summary>
    public partial class EditProductWindow : Window
    {
        private Products _product;

        public EditProductWindow(Products product)
        {
            InitializeComponent();
            _product = product;
            LoadData();
            LoadCategories();
        }

        private void LoadData()
        {
            try
            {
                NameTextBox.Text = _product.ProductName ?? "";
                PriceTextBox.Text = _product.UnitPrice.ToString("F2");
                StockTextBox.Text = _product.UnitsInStock.ToString();
                DescriptionTextBox.Text = _product.Description ?? "";
                IsActiveCheckBox.IsChecked = _product.IsActive;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void LoadCategories()
        {
            try
            {
                var categories = Connect.food.ProductCategories.ToList();
                CategoryComboBox.ItemsSource = categories;

                // Устанавливаем текущую категорию
                if (_product.CategoryID > 0)
                {
                    CategoryComboBox.SelectedValue = _product.CategoryID;
                }
                else if (categories.Any())
                {
                    CategoryComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}");
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация данных
                if (string.IsNullOrWhiteSpace(NameTextBox.Text))
                {
                    MessageBox.Show("Введите название товара");
                    NameTextBox.Focus();
                    return;
                }

                if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Введите корректную цену (больше 0)");
                    PriceTextBox.Focus();
                    PriceTextBox.SelectAll();
                    return;
                }

                if (!int.TryParse(StockTextBox.Text, out int stock) || stock < 0)
                {
                    MessageBox.Show("Введите корректное количество (0 или больше)");
                    StockTextBox.Focus();
                    StockTextBox.SelectAll();
                    return;
                }

                if (CategoryComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите категорию");
                    return;
                }

                // Обновляем данные
                _product.ProductName = NameTextBox.Text.Trim();
                _product.UnitPrice = price;
                _product.UnitsInStock = stock;
                _product.Description = DescriptionTextBox.Text.Trim();
                _product.IsActive = IsActiveCheckBox.IsChecked == true;

                var selectedCategory = (ProductCategories)CategoryComboBox.SelectedItem;
                _product.CategoryID = selectedCategory.CategoryID;

                // Сохраняем изменения
                Connect.food.SaveChanges();

                MessageBox.Show("Товар успешно обновлен!");
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}\n\nПроверьте правильность введенных данных.");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
