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
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {
        public RegistrationWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Сбрасываем ошибки
                ClearErrors();

                // Валидация данных
                if (!ValidateInput())
                    return;

                // Проверка уникальности email и логина
                if (Connect.food.Users.Any(u => u.Email == EmailTextBox.Text))
                {
                    ShowError(EmailError, "Этот email уже занят");
                    return;
                }

                if (Connect.food.Logins.Any(l => l.Username == UsernameTextBox.Text))
                {
                    ShowError(UsernameError, "Этот логин уже занят");
                    return;
                }

                // Создаем запись в таблице Logins
                var newLogin = new Logins
                {
                    Username = UsernameTextBox.Text,
                    Password = PasswordBox.Password,
                    DateCreated = DateTime.Now,
                    IsActive = true
                };

                Connect.food.Logins.Add(newLogin);
                Connect.food.SaveChanges();

                // Создаем запись в таблице Users
                var newUser = new Users
                {
                    RoleID = 1, // Роль "Клиент"
                    LoginID = newLogin.LoginID,
                    Email = EmailTextBox.Text,
                    FirstName = FirstNameTextBox.Text.Trim(),
                    LastName = LastNameTextBox.Text.Trim(),
                    PhoneNumber = PhoneTextBox.Text,
                    DateCreated = DateTime.Now,
                    IsActive = true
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

                MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти в систему.",
                              "Успешная регистрация",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);

                // Открываем окно входа
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                GeneralError.Text = $"Ошибка регистрации: {ex.Message}";
            }
        }

        private bool ValidateInput()
        {
            bool isValid = true;

            // Проверка имени
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                ShowError(FirstNameError, " Обязательное поле");
                isValid = false;
            }
            else if (FirstNameTextBox.Text.Length < 2)
            {
                ShowError(FirstNameError, " Минимум 2 символа");
                isValid = false;
            }
            else if (!Regex.IsMatch(FirstNameTextBox.Text, @"^[a-zA-Zа-яА-ЯёЁ\s\-]+$"))
            {
                ShowError(FirstNameError, " Только буквы и дефисы");
                isValid = false;
            }
            else
            {
                ShowSuccess(FirstNameError, " Корректно");
            }

            // Проверка фамилии
            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                ShowError(LastNameError, " Обязательное поле");
                isValid = false;
            }
            else if (LastNameTextBox.Text.Length < 2)
            {
                ShowError(LastNameError, " Минимум 2 символа");
                isValid = false;
            }
            else if (!Regex.IsMatch(LastNameTextBox.Text, @"^[a-zA-Zа-яА-ЯёЁ\s\-]+$"))
            {
                ShowError(LastNameError, " Только буквы и дефисы");
                isValid = false;
            }
            else
            {
                ShowSuccess(LastNameError, " Корректно");
            }

            // Проверка email
            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                ShowError(EmailError, " Обязательное поле");
                isValid = false;
            }
            else if (!IsValidEmail(EmailTextBox.Text))
            {
                ShowError(EmailError, "Неверный формат email");
                isValid = false;
            }
            else
            {
                ShowSuccess(EmailError, "Корректный формат");
            }

            // Проверка телефона
            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                ShowError(PhoneError, " Обязательное поле");
                isValid = false;
            }
            else if (!IsValidPhone(PhoneTextBox.Text))
            {
                ShowError(PhoneError, " Неверный формат телефона");
                isValid = false;
            }
            else
            {
                ShowSuccess(PhoneError, "Корректный формат");
            }

            // Проверка логина
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                ShowError(UsernameError, " Обязательное поле");
                isValid = false;
            }
            else if (UsernameTextBox.Text.Length < 3)
            {
                ShowError(UsernameError, "Минимум 3 символа");
                isValid = false;
            }
            else if (!Regex.IsMatch(UsernameTextBox.Text, @"^[a-zA-Z0-9_\-\.]+$"))
            {
                ShowError(UsernameError, " Только латиница, цифры и _ - .");
                isValid = false;
            }
            else
            {
                ShowSuccess(UsernameError, " Доступный логин");
            }

            // Проверка пароля
            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                ShowError(PasswordError, " Обязательное поле");
                isValid = false;
            }
            else if (PasswordBox.Password.Length < 6)
            {
                ShowError(PasswordError, " Минимум 6 символов");
                isValid = false;
            }
            else if (!Regex.IsMatch(PasswordBox.Password, @"^(?=.*[a-zA-Z])(?=.*\d).+$"))
            {
                ShowError(PasswordError, " Нужна буква и цифра");
                isValid = false;
            }
            else
            {
                ShowSuccess(PasswordError, " Надежный пароль");
            }

            // Проверка подтверждения пароля
            if (string.IsNullOrWhiteSpace(ConfirmPasswordBox.Password))
            {
                ShowError(ConfirmPasswordError, " Подтвердите пароль");
                isValid = false;
            }
            else if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                ShowError(ConfirmPasswordError, " Пароли не совпадают");
                isValid = false;
            }
            else if (!string.IsNullOrEmpty(PasswordBox.Password))
            {
                ShowSuccess(ConfirmPasswordError, "Пароли совпадают");
            }

            return isValid;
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

        private bool IsValidPhone(string phone)
        {
            string cleanPhone = new string(phone.Where(char.IsDigit).ToArray());
            return cleanPhone.Length >= 10 && cleanPhone.Length <= 15;
        }

        private void ShowError(TextBlock errorBlock, string message)
        {
            errorBlock.Text = message;
            errorBlock.Foreground = System.Windows.Media.Brushes.Red;
        }

        private void ShowSuccess(TextBlock errorBlock, string message)
        {
            errorBlock.Text = message;
            errorBlock.Foreground = System.Windows.Media.Brushes.Green;
        }

        private void ClearErrors()
        {
            FirstNameError.Text = "";
            LastNameError.Text = "";
            EmailError.Text = "";
            PhoneError.Text = "";
            UsernameError.Text = "";
            PasswordError.Text = "";
            ConfirmPasswordError.Text = "";
            GeneralError.Text = "";
        }

        // Обработчики событий для валидации в реальном времени
        private void FirstNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateFirstName();
        }

        private void LastNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateLastName();
        }

        private void EmailTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateEmail();
        }

        private void PhoneTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidatePhone();
        }

        private void UsernameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateUsername();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            ValidatePassword();
            ValidateConfirmPassword();
        }

        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            ValidateConfirmPassword();
        }

        // Методы валидации для реального времени
        private void ValidateFirstName()
        {
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                FirstNameError.Text = "";
            }
            else if (FirstNameTextBox.Text.Length < 2)
            {
                ShowError(FirstNameError, " Минимум 2 символа");
            }
            else if (!Regex.IsMatch(FirstNameTextBox.Text, @"^[a-zA-Zа-яА-ЯёЁ\s\-]+$"))
            {
                ShowError(FirstNameError, "Только буквы и дефисы");
            }
            else
            {
                ShowSuccess(FirstNameError, " Корректно");
            }
        }

        private void ValidateLastName()
        {
            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                LastNameError.Text = "";
            }
            else if (LastNameTextBox.Text.Length < 2)
            {
                ShowError(LastNameError, " Минимум 2 символа");
            }
            else if (!Regex.IsMatch(LastNameTextBox.Text, @"^[a-zA-Zа-яА-ЯёЁ\s\-]+$"))
            {
                ShowError(LastNameError, " Только буквы и дефисы");
            }
            else
            {
                ShowSuccess(LastNameError, " Корректно");
            }
        }

        private void ValidateEmail()
        {
            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                EmailError.Text = "";
            }
            else if (!IsValidEmail(EmailTextBox.Text))
            {
                ShowError(EmailError, " Неверный формат email");
            }
            else
            {
                ShowSuccess(EmailError, " Корректный формат");
            }
        }

        private void ValidatePhone()
        {
            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                PhoneError.Text = "";
            }
            else if (!IsValidPhone(PhoneTextBox.Text))
            {
                ShowError(PhoneError, " Неверный формат телефона");
            }
            else
            {
                ShowSuccess(PhoneError, " Корректный формат");
            }
        }

        private void ValidateUsername()
        {
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                UsernameError.Text = "";
            }
            else if (UsernameTextBox.Text.Length < 3)
            {
                ShowError(UsernameError, " Минимум 3 символа");
            }
            else if (!Regex.IsMatch(UsernameTextBox.Text, @"^[a-zA-Z0-9_\-\.]+$"))
            {
                ShowError(UsernameError, "Только латиница, цифры и _ - .");
            }
            else
            {
                ShowSuccess(UsernameError, " Доступный логин");
            }
        }

        private void ValidatePassword()
        {
            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                PasswordError.Text = "";
            }
            else if (PasswordBox.Password.Length < 6)
            {
                ShowError(PasswordError, " Минимум 6 символов");
            }
            else if (!Regex.IsMatch(PasswordBox.Password, @"^(?=.*[a-zA-Z])(?=.*\d).+$"))
            {
                ShowError(PasswordError, " Нужна буква и цифра");
            }
            else
            {
                ShowSuccess(PasswordError, " Надежный пароль");
            }
        }

        private void ValidateConfirmPassword()
        {
            if (string.IsNullOrWhiteSpace(ConfirmPasswordBox.Password))
            {
                ConfirmPasswordError.Text = "";
            }
            else if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                ShowError(ConfirmPasswordError, "Пароли не совпадают");
            }
            else if (!string.IsNullOrEmpty(PasswordBox.Password))
            {
                ShowSuccess(ConfirmPasswordError, " Пароли совпадают");
            }
        }

        private void LoginLink_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}
