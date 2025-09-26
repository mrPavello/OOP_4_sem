using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ForExams
{
    /// <summary>
    /// Логика взаимодействия для Var4_2.xaml
    /// </summary>
    public partial class Var4_2 : Window
    {
        private bool isUpdating = false;
        private Random random = new Random();

        public Var4_2()
        {
            InitializeComponent();
            UpdateTemperatureDescription(0, "Celsius");
        }

        private void NumberTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;

            // Разрешаем только цифры, минус и запятую/точку
            if (!char.IsDigit(e.Text, 0) && e.Text != "-" && e.Text != "," && e.Text != ".")
            {
                e.Handled = true;
                return;
            }

            // Проверяем, чтобы минус был только в начале
            if (e.Text == "-" && textBox.Text.Contains("-"))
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

            // Заменяем точку на запятую для корректного парсинга
            if (e.Text == ".")
            {
                e.Handled = true;
                textBox.Text += ",";
                textBox.CaretIndex = textBox.Text.Length;
            }
        }

        private void TemperatureTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (isUpdating) return;

            var textBox = sender as TextBox;
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                ClearResults();
                return;
            }

            if (!double.TryParse(textBox.Text.Replace(".", ","), out double temperature))
            {
                ShowError("Некорректное число!");
                return;
            }

            string sourceType = textBox.Tag as string;
            ConvertTemperature(temperature, sourceType);
        }

        private void ConvertTemperature(double temperature, string sourceType)
        {
            try
            {
                isUpdating = true;

                double convertedTemp;
                string resultText;

                if (sourceType == "Celsius")
                {
                    // Конвертация из Цельсия в Фаренгейт
                    convertedTemp = CelsiusToFahrenheit(temperature);
                    FahrenheitTextBox.Text = convertedTemp.ToString("F2");
                    resultText = $"{temperature}°C = {convertedTemp:F2}°F";
                }
                else // Fahrenheit
                {
                    // Конвертация из Фаренгейта в Цельсий
                    convertedTemp = FahrenheitToCelsius(temperature);
                    CelsiusTextBox.Text = convertedTemp.ToString("F2");
                    resultText = $"{temperature}°F = {convertedTemp:F2}°C";
                }

                // Обновляем индикатор температуры (используем Цельсий для шкалы)
                double tempForScale = sourceType == "Celsius" ? temperature : convertedTemp;
                UpdateTemperatureIndicator(tempForScale);
                UpdateTemperatureDescription(tempForScale, "Celsius");

                ResultTextBlock.Text = resultText;
                ResultTextBlock.Foreground = Brushes.DarkGreen;
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка конвертации: {ex.Message}");
            }
            finally
            {
                isUpdating = false;
            }
        }

        private double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        private double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        private void UpdateTemperatureIndicator(double celsius)
        {
            // Нормализуем температуру для шкалы от -50°C до +50°C
            double normalized = (celsius + 50) / 100; // от 0 до 1
            normalized = Math.Max(0, Math.Min(1, normalized)); // Ограничиваем диапазон

            double indicatorPosition = normalized * TemperatureBar.ActualWidth;
            TemperatureIndicator.Margin = new Thickness(indicatorPosition, 2, 0, 2);

            // Меняем цвет индикатора в зависимости от температуры
            if (celsius < 0)
                TemperatureIndicator.Background = new SolidColorBrush(Color.FromRgb(100, 150, 255)); // Синий
            else if (celsius < 15)
                TemperatureIndicator.Background = new SolidColorBrush(Color.FromRgb(100, 200, 100)); // Зеленый
            else if (celsius < 30)
                TemperatureIndicator.Background = Brushes.Orange;
            else
                TemperatureIndicator.Background = Brushes.Red;
        }

        private void UpdateTemperatureDescription(double celsius, string sourceType)
        {
            string description = "";

            if (celsius < -273.15)
            {
                description = "❄️ Ниже абсолютного нуля! Физически невозможно.";
            }
            else if (celsius < -50)
            {
                description = "❄️ Экстремально холодно! Температура Антарктиды.";
            }
            else if (celsius < -20)
            {
                description = "❄️ Очень холодно! Зимняя температура в Сибири.";
            }
            else if (celsius < 0)
            {
                description = "⛄ Холодно! Температура замерзания воды.";
            }
            else if (celsius < 10)
            {
                description = "🍃 Прохладно! Осенняя погода.";
            }
            else if (celsius < 20)
            {
                description = "🌤️ Комфортно! Идеальная комнатная температура.";
            }
            else if (celsius < 30)
            {
                description = "☀️ Тепло! Летняя погода.";
            }
            else if (celsius < 40)
            {
                description = "🔥 Жарко! Температура в сауне.";
            }
            else if (celsius < 100)
            {
                description = "🔥 Очень жарко! Температура кипения воды.";
            }
            else
            {
                description = "💀 Экстремально жарко! Опасно для жизни.";
            }

            // Добавляем эталонные точки
            description += $"\n\nЭталонные точки:\n";
            description += $"• Абсолютный ноль: -273.15°C = -459.67°F\n";
            description += $"• Замерзание воды: 0°C = 32°F\n";
            description += $"• Комнатная температура: 20°C = 68°F\n";
            description += $"• Температура тела: 37°C = 98.6°F\n";
            description += $"• Кипение воды: 100°C = 212°F";

            DescriptionTextBlock.Text = description;
        }

        private void ShowError(string message)
        {
            ResultTextBlock.Text = $"❌ {message}";
            ResultTextBlock.Foreground = Brushes.Red;
            DescriptionTextBlock.Text = "Пожалуйста, введите корректное числовое значение.";
        }

        private void ClearResults()
        {
            ResultTextBlock.Text = "Введите температуру для конвертации";
            ResultTextBlock.Foreground = Brushes.Gray;
            DescriptionTextBlock.Text = "";
            TemperatureIndicator.Margin = new Thickness(0, 2, 0, 2);
        }

        private void SwapButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(CelsiusTextBox.Text) &&
                !string.IsNullOrEmpty(FahrenheitTextBox.Text))
            {
                string temp = CelsiusTextBox.Text;
                CelsiusTextBox.Text = FahrenheitTextBox.Text;
                FahrenheitTextBox.Text = temp;
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            CelsiusTextBox.Clear();
            FahrenheitTextBox.Clear();
            ClearResults();
            CelsiusTextBox.Focus();
        }

        private void RandomButton_Click(object sender, RoutedEventArgs e)
        {
            // Генерируем случайную температуру от -100°C до +200°C
            double randomCelsius = Math.Round(random.NextDouble() * 300 - 100, 1);
            CelsiusTextBox.Text = randomCelsius.ToString();
        }

        // Корректируем индикатор при изменении размера окна
        private void TemperatureBar_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(CelsiusTextBox.Text) &&
                double.TryParse(CelsiusTextBox.Text.Replace(".", ","), out double celsius))
            {
                UpdateTemperatureIndicator(celsius);
            }
        }

        // Обработка нажатия Enter
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                MoveFocusToNextTextBox(sender as TextBox);
            }
        }

        private void MoveFocusToNextTextBox(TextBox currentTextBox)
        {
            if (currentTextBox == CelsiusTextBox)
                FahrenheitTextBox.Focus();
            else
                CelsiusTextBox.Focus();
        }
    }
}
