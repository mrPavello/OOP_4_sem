using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ForExams
{
    /// <summary>
    /// Логика взаимодействия для Var8_2.xaml
    /// </summary>
    public partial class Var8_2 : Window
    {
        private ObservableCollection<NumberCheck> checkHistory;
        private Random random;

        public Var8_2()
        {
            InitializeComponent();
            checkHistory = new ObservableCollection<NumberCheck>();
            HistoryDataGrid.ItemsSource = checkHistory;
            random = new Random();
            UpdateStatistics();
        }

        private void NumberTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Разрешаем только цифры, минус и запятую/точку
            if (!char.IsDigit(e.Text, 0) && e.Text != "-" && e.Text != "," && e.Text != ".")
            {
                e.Handled = true;
            }

            // Проверяем, чтобы минус был только в начале
            if (e.Text == "-" && (sender as TextBox).Text.Contains("-"))
            {
                e.Handled = true;
            }

            // Проверяем, чтобы запятая/точка была только одна
            if ((e.Text == "," || e.Text == ".") &&
                ((sender as TextBox).Text.Contains(",") || (sender as TextBox).Text.Contains(".")))
            {
                e.Handled = true;
            }
        }

        private void NumberTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ResultBorder.Visibility = Visibility.Collapsed;
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            CheckNumber();
        }

        private void CheckNumber()
        {
            if (string.IsNullOrWhiteSpace(NumberTextBox.Text))
            {
                MessageBox.Show("Введите число для проверки!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(NumberTextBox.Text.Replace(".", ","), out double number))
            {
                ShowResult("❌", "Некорректное число!", Brushes.Red);
                return;
            }

            // Проверяем четность разными методами
            bool isEven = CheckEvennessByDifferentMethods(number, out string methodUsed);

            string result = isEven ? "Четное" : "Нечетное";
            string icon = isEven ? "✅" : "❌";

            ShowResult(icon, $"{number} - {result}", isEven ? Brushes.Green : Brushes.Red);

            // Добавляем в историю
            var check = new NumberCheck
            {
                Index = checkHistory.Count + 1,
                Number = number,
                Result = result,
                CheckTime = DateTime.Now,
                Method = methodUsed
            };

            checkHistory.Insert(0, check); // Добавляем в начало
            UpdateStatistics();
        }

        private bool CheckEvennessByDifferentMethods(double number, out string methodUsed)
        {
            // Проверяем, целое ли число
            if (number % 1 != 0)
            {
                methodUsed = "Дробное число";
                return false;
            }

            long integerNumber = (long)number;

            // Метод 1: Остаток от деления на 2
            if (integerNumber % 2 == 0)
            {
                methodUsed = "Остаток от деления на 2";
                return true;
            }

            // Метод 2: Побитовая операция
            if ((integerNumber & 1) == 0)
            {
                methodUsed = "Побитовая операция AND";
                return true;
            }

            // Метод 3: Деление на 2 и умножение на 2
            if (integerNumber / 2 * 2 == integerNumber)
            {
                methodUsed = "Деление/умножение на 2";
                return true;
            }

            methodUsed = "Нечетное (все методы)";
            return false;
        }

        private void ShowResult(string icon, string text, Brush color)
        {
            ResultIcon.Text = icon;
            ResultText.Text = text;
            ResultText.Foreground = color;
            ResultBorder.Background = color == Brushes.Green ?
                new SolidColorBrush(Color.FromArgb(50, 0, 255, 0)) :
                new SolidColorBrush(Color.FromArgb(50, 255, 0, 0));
            ResultBorder.Visibility = Visibility.Visible;
        }

        private void UpdateStatistics()
        {
            int total = checkHistory.Count;
            int evenCount = 0;
            int oddCount = 0;

            foreach (var check in checkHistory)
            {
                if (check.Result == "Четное") evenCount++;
                else if (check.Result == "Нечетное") oddCount++;
            }

            StatisticsText.Text = $"📊 Статистика: Всего проверок: {total} | Четных: {evenCount} | Нечетных: {oddCount}";
        }

        private void ClearHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            checkHistory.Clear();
            UpdateStatistics();
            ResultBorder.Visibility = Visibility.Collapsed;
            NumberTextBox.Clear();
        }

        private void RandomNumberButton_Click(object sender, RoutedEventArgs e)
        {
            // Генерируем случайное число от -100 до 100
            double randomNumber = random.Next(-100, 101);

            // Иногда добавляем дробную часть
            if (random.Next(0, 4) == 0) // 25% вероятность
            {
                randomNumber += Math.Round(random.NextDouble(), 2);
            }

            NumberTextBox.Text = randomNumber.ToString();
            CheckNumber();
        }

        private void NumberTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                CheckNumber();
            }
        }
    }

    public class NumberCheck : INotifyPropertyChanged
    {
        private int _index;
        private double _number;
        private string _result;
        private DateTime _checkTime;
        private string _method;

        public int Index
        {
            get => _index;
            set { _index = value; OnPropertyChanged(nameof(Index)); }
        }

        public double Number
        {
            get => _number;
            set { _number = value; OnPropertyChanged(nameof(Number)); }
        }

        public string Result
        {
            get => _result;
            set { _result = value; OnPropertyChanged(nameof(Result)); }
        }

        public DateTime CheckTime
        {
            get => _checkTime;
            set { _checkTime = value; OnPropertyChanged(nameof(CheckTime)); }
        }

        public string Method
        {
            get => _method;
            set { _method = value; OnPropertyChanged(nameof(Method)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

