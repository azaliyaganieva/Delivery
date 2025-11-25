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
    /// Логика взаимодействия для UsersManagementPage.xaml
    /// </summary>
    public partial class UsersManagementPage : Page
    {
        public UsersManagementPage()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                var users = Connect.food.Users
                    .Include("Roles")
                    .OrderBy(u => u.UserID)
                    .ToList();

                UsersGrid.ItemsSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}");
            }
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            var addUserWindow = new AddUserWindow();
            if (addUserWindow.ShowDialog() == true)
            {
                LoadUsers();
                MessageBox.Show("Пользователь успешно добавлен!");
            }
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int userId = (int)button.Tag;

            var user = Connect.food.Users.Find(userId);
            if (user != null)
            {
                var editWindow = new EditUserWindow(user);
                if (editWindow.ShowDialog() == true)
                {
                    LoadUsers();
                    MessageBox.Show("Данные пользователя обновлены!");
                }
            }
        }

        private void DeactivateUser_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int userId = (int)button.Tag;

            var user = Connect.food.Users.Find(userId);
            if (user != null)
            {
                // Нельзя деактивировать самого себя
                if (user.UserID == CurrentUser.UserID)
                {
                    MessageBox.Show("Нельзя деактивировать свой собственный аккаунт!");
                    return;
                }

                var result = MessageBox.Show(
                    $"Вы уверены, что хотите деактивировать пользователя {user.FirstName} {user.LastName}?",
                    "Подтверждение деактивации",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    user.IsActive = false;
                    Connect.food.SaveChanges();
                    LoadUsers();
                    MessageBox.Show("Пользователь деактивирован!");
                }
            }
        }

        private void ActivateUser_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int userId = (int)button.Tag;

            var user = Connect.food.Users.Find(userId);
            if (user != null)
            {
                user.IsActive = true;
                Connect.food.SaveChanges();
                LoadUsers();
                MessageBox.Show("Пользователь активирован!");
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }
    }
}
