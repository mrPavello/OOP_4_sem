using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ForExams
{
    /// <summary>
    /// Логика взаимодействия для Var3_2.xaml
    /// </summary>
    public partial class Var3_2 : Window
    {
        private bool isUpdatingFromSlider = false;
        private bool isUpdatingFromTextBox = false;
        private Random random = new Random();

        public Var3_2()
        {
            InitializeComponent();
            UpdateValues(ValueSlider.Value);
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (isUpdatingFromTextBox) return;

            isUpdatingFromSlider = true;
            UpdateValues(e.NewValue);
            isUpdatingFromSlider = false;
        }

        private void CurrentValueTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (isUpdatingFromSlider) return;

            if (string.IsNullOrWhiteSpace(CurrentValueTextBox.Text))
            {
                return;
            }

            if (double.TryParse(CurrentValueTextBox.Text.Replace(".", ","), out double value))
            {
                isUpdatingFromTextBox = true;

                // Ограничиваем значение диапазоном слайдера
                value = Math.Max(ValueSlider.Minimum, Math.Min(ValueSlider.Maximum, value));

                ValueSlider.Value = value;
                UpdateValues(value);

                isUpdatingFromTextBox = false;
            }
            else
            {
                // Если введено некорректное значение, показываем ошибку
                CurrentValueTextBox.Background = Brushes.LightPink;
            }
        }

        private void UpdateValues(double value)
        {
            // Основные значения
            double squaredValue = value * value;

            // Обновляем текстбоксы
            CurrentValueTextBox.Text = value.ToString("F2");
            SquaredValueTextBox.Text = squaredValue.ToString("F2");

            // Обновляем визуализацию
            UpdateVisualization(value, squaredValue);

            // Сбрасываем цвет фона если был ошибочный
            CurrentValueTextBox.Background = Brushes.White;
        }

        private void UpdateVisualization(double value, double squaredValue)
        {
            // Максимальная высота для визуализации (150px)
            double maxHeight = 150;
            double maxSquareValue = ValueSlider.Maximum * ValueSlider.Maximum;

            // Высота заполнения для значения (0-100 -> 0-150px)
            double valueHeight = (value / ValueSlider.Maximum) * maxHeight;
            ValueFill.Height = valueHeight;

            // Высота заполнения для квадрата (0-10000 -> 0-150px)
            double squareHeight = (squaredValue / maxSquareValue) * maxHeight;
            SquareFill.Height = squareHeight;

            // Обновляем подписи
            ValueText.Text = value.ToString("F1");
            SquareText.Text = squaredValue.ToString("F0");

            // Меняем цвет в зависимости от величины
            UpdateFillColors(value, squaredValue);
        }

        private void UpdateFillColors(double value, double squaredValue)
        {
            // Градиент цвета для значения
            if (value < 25)
                ValueFill.Background = new SolidColorBrush(Color.FromRgb(100, 150, 255)); // Синий
            else if (value < 50)
                ValueFill.Background = new SolidColorBrush(Color.FromRgb(100, 200, 100)); // Зеленый
            else if (value < 75)
                ValueFill.Background = Brushes.Orange;
            else
                ValueFill.Background = Brushes.Red;

            // Градиент цвета для квадрата
            double maxSquare = ValueSlider.Maximum * ValueSlider.Maximum;
            double squareRatio = squaredValue / maxSquare;

            if (squareRatio < 0.25)
                SquareFill.Background = new SolidColorBrush(Color.FromRgb(100, 200, 100)); // Зеленый
            else if (squareRatio < 0.5)
                SquareFill.Background = Brushes.LightGreen;
            else if (squareRatio < 0.75)
                SquareFill.Background = Brushes.Orange;
            else
                SquareFill.Background = Brushes.Red;
        }

        private void NumberTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;

            // Разрешаем только цифры и запятую/точку
            if (!char.IsDigit(e.Text, 0) && e.Text != "," && e.Text != ".")
            {
                e.Handled = true;
                return;
            }

            // Проверяем, чтобы запятая/точка была только одна
            if ((e.Text == "," || e.Text == ".") &&
                (textBox.Text.Contains(",") || textBox.Text.Contains(".")))
            {
                e.Handled = true;
                return;
            }

            // Заменяем точку на запятую
            if (e.Text == ".")
            {
                e.Handled = true;
                textBox.Text += ",";
                textBox.CaretIndex = textBox.Text.Length;
            }
        }

        private void IncreaseButton_Click(object sender, RoutedEventArgs e)
        {
            double newValue = ValueSlider.Value + 1;
            if (newValue <= ValueSlider.Maximum)
            {
                ValueSlider.Value = newValue;
            }
        }

        private void DecreaseButton_Click(object sender, RoutedEventArgs e)
        {
            double newValue = ValueSlider.Value - 1;
            if (newValue >= ValueSlider.Minimum)
            {
                ValueSlider.Value = newValue;
            }
        }

        private void RandomButton_Click(object sender, RoutedEventArgs e)
        {
            double randomValue = random.NextDouble() * ValueSlider.Maximum;
            ValueSlider.Value = Math.Round(randomValue, 2);
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            ValueSlider.Value = 50; // Среднее значение
        }

        // Обработка нажатия Enter в текстбоксе
        private void CurrentValueTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                // Принудительно обновляем значение
                if (double.TryParse(CurrentValueTextBox.Text.Replace(".", ","), out double value))
                {
                    value = Math.Max(ValueSlider.Minimum, Math.Min(ValueSlider.Maximum, value));
                    ValueSlider.Value = value;
                }

                // Убираем фокус с текстбокса
                SquaredValueTextBox.Focus();
            }
        }

        // Обновляем визуализацию при изменении размера окна
        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateVisualization(ValueSlider.Value, ValueSlider.Value * ValueSlider.Value);
        }

    }
}
