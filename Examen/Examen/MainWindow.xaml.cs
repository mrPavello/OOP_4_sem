using System;
using System.Windows;
using System.Windows.Controls;

namespace Examen
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DatePicker.SelectedDate = DateTime.Today;
            InitClass();
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DatePicker.SelectedDate.HasValue)
            {
                var birthDate = DatePicker.SelectedDate.Value;
                var today = DateTime.Today;

                int age = today.Year - birthDate.Year;
                if (birthDate > today.AddYears(-age)) --age;

                AgeTextBox.Text = age.ToString();

                if (birthDate.Month == today.Month && birthDate.Day == today.Day && age != 0)
                {
                    MessageBox.Show($"Поздравляем, сегодня вам исполнилось {age}!");
                }
            }

        }
        public void InitClass()
        {
            Movie movie = new Movie("title", "director", 1999);
            ClassTest.Text = movie.GetInfo();
        }
    }
}
