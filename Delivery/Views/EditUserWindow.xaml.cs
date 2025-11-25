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
    /// Логика взаимодействия для EditUserWindow.xaml
    /// </summary>
    public partial class EditUserWindow : Window
    {
        private Users _user;

        public EditUserWindow(Users user)
        {
            InitializeComponent();
            _user = user;
            LoadData();
        }

        private void LoadData()
        {
            FirstNameTextBox.Text = _user.FirstName;
            LastNameTextBox.Text = _user.LastName;
            PhoneTextBox.Text = _user.PhoneNumber;
            IsActiveCheckBox.IsChecked = _user.IsActive;

            // Загружаем роли
            var roles = Connect.food.Roles.ToList();
            RoleComboBox.ItemsSource = roles;
            RoleComboBox.SelectedValue = _user.RoleID;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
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

            _user.FirstName = FirstNameTextBox.Text;
            _user.LastName = LastNameTextBox.Text;
            _user.PhoneNumber = PhoneTextBox.Text;
            _user.IsActive = IsActiveCheckBox.IsChecked == true;

            var selectedRole = (Roles)RoleComboBox.SelectedItem;
            if (selectedRole != null)
            {
                _user.RoleID = selectedRole.RoleID;
            }

            this.DialogResult = true;
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
