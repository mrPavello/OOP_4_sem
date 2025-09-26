using System;
using System.Windows;
using System.Windows.Controls;

namespace ForExams
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            BirthDatePicker.SelectedDate = DateTime.Today;
        }

        private void BirthDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (BirthDatePicker.SelectedDate.HasValue)
            {
                var birthDate = BirthDatePicker.SelectedDate.Value;
                var today = DateTime.Today;

                int age = today.Year - birthDate.Year;
                if (birthDate.Date > today.AddYears(-age)) age--;

                AgeTextBlock.Text = age.ToString();

                if (birthDate.Month == today.Month && birthDate.Day == today.Day && age != 0)
                {
                    MessageBox.Show($"Поздравляем! Сегодня вам исполнилось {age}");
                }
            }
        }
    }
}
