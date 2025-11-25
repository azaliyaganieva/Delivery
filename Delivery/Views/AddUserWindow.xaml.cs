using Delivery.DBCon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для AddUserWindow.xaml
    /// </summary>
    public partial class AddUserWindow : Window
    {
        public AddUserWindow()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            var roles = Connect.food.Roles.ToList();
            RoleComboBox.ItemsSource = roles;
            if (roles.Any())
                RoleComboBox.SelectedIndex = 0;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация данных
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                MessageBox.Show("Введите имя пользователя");
                return;
            }

            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Введите фамилию пользователя");
                return;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text) || !IsValidEmail(EmailTextBox.Text))
            {
                MessageBox.Show("Введите корректный email");
                return;
            }

            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                MessageBox.Show("Введите логин пользователя");
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Введите пароль пользователя");
                return;
            }

            // Проверка уникальности email и логина
            if (Connect.food.Users.Any(u => u.Email == EmailTextBox.Text))
            {
                MessageBox.Show("Пользователь с таким email уже существует");
                return;
            }

            if (Connect.food.Logins.Any(l => l.Username == UsernameTextBox.Text))
            {
                MessageBox.Show("Пользователь с таким логином уже существует");
                return;
            }

            try
            {
                // Создаем запись в таблице Logins
                var newLogin = new Logins
                {
                    Username = UsernameTextBox.Text,
                    Password = PasswordBox.Password,
                    DateCreated = DateTime.Now,
                    IsActive = IsActiveCheckBox.IsChecked == true
                };

                Connect.food.Logins.Add(newLogin);
                Connect.food.SaveChanges();

                // Создаем запись в таблице Users
                var selectedRole = (Roles)RoleComboBox.SelectedItem;
                var newUser = new Users
                {
                    RoleID = selectedRole.RoleID,
                    LoginID = newLogin.LoginID,
                    Email = EmailTextBox.Text,
                    FirstName = FirstNameTextBox.Text.Trim(),
                    LastName = LastNameTextBox.Text.Trim(),
                    PhoneNumber = PhoneTextBox.Text,
                    DateCreated = DateTime.Now,
                    IsActive = IsActiveCheckBox.IsChecked == true
                };

                Connect.food.Users.Add(newUser);
                Connect.food.SaveChanges();

                // Создаем основной адрес для пользователя
                var defaultAddress = new Addresses
                {
                    UserID = newUser.UserID,
                    CityID = 1, // Москва по умолчанию
                    AddressLine1 = "Укажите ваш адрес",
                    PostalCode = "000000",
                    IsPrimary = true
                };

                Connect.food.Addresses.Add(defaultAddress);
                Connect.food.SaveChanges();

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении пользователя: {ex.Message}");
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
