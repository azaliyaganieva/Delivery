using Delivery.DBCon;
using Delivery.Models;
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
    /// Логика взаимодействия для ClientProfilePage.xaml
    /// </summary>
    public partial class ClientProfilePage : Page
    {
        public ClientProfilePage()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            var user = Connect.food.Users.Find(CurrentUser.UserID);
            if (user != null)
            {
                FirstNameBox.Text = user.FirstName;
                LastNameBox.Text = user.LastName;
                PhoneBox.Text = user.PhoneNumber;
                EmailBox.Text = user.Email;
            }
        }

        private void SaveProfile_Click(object sender, RoutedEventArgs e)
        {
            var user = Connect.food.Users.Find(CurrentUser.UserID);
            if (user != null)
            {
                user.FirstName = FirstNameBox.Text;
                user.LastName = LastNameBox.Text;
                user.PhoneNumber = PhoneBox.Text;
                Connect.food.SaveChanges();
                MessageBox.Show("Данные сохранены");
            }
        }
    }
}
