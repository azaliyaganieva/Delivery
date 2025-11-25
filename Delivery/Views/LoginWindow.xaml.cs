using Delivery.DBCon;
using Delivery.Models;
using System;
using System.Linq;
using System.Windows;

namespace Delivery.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;

            try
            {
                var user = Connect.food.Users
                    .FirstOrDefault(u => u.Email == email && u.IsActive == true);

                if (user != null)
                {
                    var login = Connect.food.Logins
                        .FirstOrDefault(l => l.LoginID == user.LoginID && l.Password == password && l.IsActive == true);

                    if (login != null)
                    {
                        var role = Connect.food.Roles.FirstOrDefault(r => r.RoleID == user.RoleID);

                        CurrentUser.UserID = user.UserID;
                        CurrentUser.FirstName = user.FirstName;
                        CurrentUser.RoleName = role != null ? role.RoleName : "Клиент";
                        CurrentUser.RoleID = user.RoleID;

                        MessageBox.Show("Добро пожаловать, " + user.FirstName + "!");

                        var mainWindow = new MainWindow();
                        mainWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        ErrorText.Text = "Неверный пароль";
                    }
                }
                else
                {
                    ErrorText.Text = "Пользователь с таким email не найден";
                }
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Ошибка: " + ex.Message;
            }
        }

        private void RegisterLink_Click(object sender, RoutedEventArgs e)
        {
            var registrationWindow = new RegistrationWindow();
            registrationWindow.Show();
            this.Close();
        }
    }
}