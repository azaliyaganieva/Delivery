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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Delivery.Pages
{
    /// <summary>
    /// Логика взаимодействия для CustomerExperiencePage.xaml
    /// </summary>
    public partial class CustomerExperiencePage : Page
    {
        public CustomerExperiencePage()
        {
            InitializeComponent();
            LoadCustomerExperience();
        }

        private void LoadCustomerExperience()
        {
            // Статистика отзывов
            int totalReviews = Connect.food.Reviews.Count();

            // Средний рейтинг товаров
            decimal avgProductRating = 0;
            if (Connect.food.Reviews.Any())
            {
                avgProductRating = (decimal)Connect.food.Reviews.Average(r => r.Rating);
            }

            // Средний рейтинг курьеров
            decimal avgCourierRating = 0;
            if (Connect.food.CourierRatings.Any())
            {
                avgCourierRating = (decimal)Connect.food.CourierRatings.Average(cr => cr.Rating);
            }

            TotalReviewsText.Text = "Всего отзывов: " + totalReviews;
            AvgProductRatingText.Text = "Средний рейтинг товаров: " + avgProductRating.ToString("F1");
            AvgCourierRatingText.Text = "Средний рейтинг курьеров: " + avgCourierRating.ToString("F1");
        }
    }
}
