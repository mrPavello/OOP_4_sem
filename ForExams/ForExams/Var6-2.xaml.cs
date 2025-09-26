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
    /// Логика взаимодействия для Var6_2.xaml
    /// </summary>
    public partial class Var6_2 : Window
    {
        private ObservableCollection<CalculationHistory> history;
        private Random random;

        public Var6_2()
        {
            InitializeComponent();
            history = new ObservableCollection<CalculationHistory>();
            HistoryDataGrid.ItemsSource = history;
            random = new Random();
            OperationComboBox.SelectedIndex = 0; // Выбираем сложение по умолчанию
        }

        public class CalculationHistory : INotifyPropertyChanged
        {
            private int _index;
            private string _expression;
            private string _result;
            private DateTime _time;

            public int Index
            {
                get => _index;
                set { _index = value; OnPropertyChanged(nameof(Index)); }
            }

            public string Expression
            {
                get => _expression;
                set { _expression = value; OnPropertyChanged(nameof(Expression)); }
            }

            public string Result
            {
                get => _result;
                set { _result = value; OnPropertyChanged(nameof(Result)); }
            }

            public DateTime Time
            {
                get => _time;
                set { _time = value; OnPropertyChanged(nameof(Time)); }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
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

        private void NumberTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateInputs();
        }

        private void OperationComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ValidateInputs();
        }

        private void ValidateInputs()
        {
            bool firstNumberValid = double.TryParse(FirstNumberTextBox.Text.Replace(".", ","), out _);
            bool secondNumberValid = double.TryParse(SecondNumberTextBox.Text.Replace(".", ","), out _);

            FirstNumberTextBox.Background = firstNumberValid || string.IsNullOrEmpty(FirstNumberTextBox.Text)
                ? Brushes.White : Brushes.LightPink;

            SecondNumberTextBox.Background = secondNumberValid || string.IsNullOrEmpty(SecondNumberTextBox.Text)
                ? Brushes.White : Brushes.LightPink;
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            Calculate();
        }

        private void Calculate()
        {
            try
            {
                // Проверяем валидность введенных чисел
                if (!double.TryParse(FirstNumberTextBox.Text.Replace(".", ","), out double firstNumber) ||
                    !double.TryParse(SecondNumberTextBox.Text.Replace(".", ","), out double secondNumber))
                {
                    ShowResult("❌ Введите корректные числа!", Brushes.Red);
                    return;
                }

                if (OperationComboBox.SelectedItem is ComboBoxItem selectedOperation)
                {
                    string operation = selectedOperation.Tag as string;
                    double result = 0;
                    string expression = "";
                    string operationSymbol = "";

                    // Выполняем операцию в зависимости от выбора
                    switch (operation)
                    {
                        case "Add":
                            result = firstNumber + secondNumber;
                            operationSymbol = "+";
                            break;
                        case "Subtract":
                            result = firstNumber - secondNumber;
                            operationSymbol = "-";
                            break;
                        case "Multiply":
                            result = firstNumber * secondNumber;
                            operationSymbol = "×";
                            break;
                        case "Divide":
                            if (secondNumber == 0)
                            {
                                ShowResult("❌ Деление на ноль невозможно!", Brushes.Red);
                                return;
                            }
                            result = firstNumber / secondNumber;
                            operationSymbol = "÷";
                            break;
                    }

                    // Формируем выражение для отображения
                    expression = $"{firstNumber} {operationSymbol} {secondNumber}";

                    // Отображаем результат
                    string resultText = $"{expression} = {result}";
                    ShowResult(resultText, Brushes.Green);

                    // Добавляем в историю
                    AddToHistory(expression, result.ToString("F6").TrimEnd('0').TrimEnd(','));
                }
                else
                {
                    ShowResult("❌ Выберите операцию!", Brushes.Red);
                    return;
                }

            }
            catch (Exception ex)
            {
                ShowResult($"❌ Ошибка: {ex.Message}", Brushes.Red);
            }
        }

        private void ShowResult(string text, Brush color)
        {
            ResultTextBlock.Text = text;
            ResultTextBlock.Foreground = color;
        }

        private void AddToHistory(string expression, string result)
        {
            var historyItem = new CalculationHistory
            {
                Index = history.Count + 1,
                Expression = expression,
                Result = result,
                Time = DateTime.Now
            };

            history.Insert(0, historyItem); // Добавляем в начало списка

            // Ограничиваем историю 50 записями
            if (history.Count > 50)
            {
                history.RemoveAt(history.Count - 1);
            }
        }

        private void CopyResultButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(ResultTextBlock.Text) &&
                !ResultTextBlock.Text.StartsWith("Введите числа") &&
                !ResultTextBlock.Text.StartsWith("❌"))
            {
                try
                {
                    // Копируем только числовой результат (после знака =)
                    string result = ResultTextBlock.Text;
                    if (result.Contains("="))
                    {
                        string numericResult = result.Split('=')[1].Trim();
                        Clipboard.SetText(numericResult);
                    }
                    else
                    {
                        Clipboard.SetText(result);
                    }

                    // Визуальное подтверждение копирования
                    var originalContent = (sender as Button).Content;
                    (sender as Button).Content = "✅";

                    var timer = new System.Windows.Threading.DispatcherTimer();
                    timer.Interval = TimeSpan.FromSeconds(1);
                    timer.Tick += (s, args) =>
                    {
                        (sender as Button).Content = originalContent;
                        timer.Stop();
                    };
                    timer.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка копирования: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            FirstNumberTextBox.Clear();
            SecondNumberTextBox.Clear();
            OperationComboBox.SelectedIndex = 0;
            ShowResult("Введите числа и выберите операцию", Brushes.Black);
            FirstNumberTextBox.Focus();
        }

        private void ClearHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            history.Clear();
        }

        // Обработка нажатия Enter для вычисления
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Calculate();
            }
        }

        // Генерация случайных чисел для тестирования
        private void GenerateRandomNumbers()
        {
            double num1 = Math.Round(random.NextDouble() * 100 - 50, 2); // от -50 до 50
            double num2 = Math.Round(random.NextDouble() * 100 - 50, 2); // от -50 до 50

            // Избегаем деления на очень маленькие числа
            if (Math.Abs(num2) < 0.1) num2 = 1.0;

            FirstNumberTextBox.Text = num1.ToString();
            SecondNumberTextBox.Text = num2.ToString();
        }

        // Двойной клик по полю ввода для генерации случайных чисел
        private void NumberTextBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            GenerateRandomNumbers();
        }

    }
}
