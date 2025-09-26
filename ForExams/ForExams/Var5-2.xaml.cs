using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ForExams
{
    /// <summary>
    /// Логика взаимодействия для Var5_2.xaml
    /// </summary>
    public partial class Var5_2 : Window
    {
        public Var5_2()
        {
            InitializeComponent();
            UpdateStatistics(""); // Инициализируем с нулевыми значениями
        }

        private void InputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string text = InputTextBox.Text;
            UpdateStatistics(text);
        }

        private void UpdateStatistics(string text)
        {
            // Основная статистика
            int totalChars = text.Length;
            int wordCount = CountWords(text);
            int lineCount = CountLines(text);
            int spaceCount = CountSpaces(text);

            // Обновляем основные счетчики
            TotalCharsText.Text = totalChars.ToString("N0");
            WordsCountText.Text = wordCount.ToString("N0");
            LinesCountText.Text = lineCount.ToString("N0");
            SpacesCountText.Text = spaceCount.ToString("N0");

            // Детальная статистика
            UpdateDetailedStatistics(text);
        }

        private int CountWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            // Разделяем текст на слова, игнорируя множественные пробелы и пустые строки
            string[] words = text.Split(new[] { ' ', '\t', '\n', '\r' },
                                      StringSplitOptions.RemoveEmptyEntries);

            return words.Length;
        }

        private int CountLines(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 1; // Пустой текст - одна строка

            int lineCount = 1; // Начинаем с 1, так как даже пустой текст - это одна строка

            foreach (char c in text)
            {
                if (c == '\n')
                    lineCount++;
            }

            return lineCount;
        }

        private int CountSpaces(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            int spaceCount = 0;
            foreach (char c in text)
            {
                if (char.IsWhiteSpace(c))
                    spaceCount++;
            }

            return spaceCount;
        }

        private void UpdateDetailedStatistics(string text)
        {
            var stats = new List<StatItem>();

            if (!string.IsNullOrEmpty(text))
            {
                // Статистика по типам символов
                int letters = 0, digits = 0, punctuation = 0, other = 0;
                int upperCase = 0, lowerCase = 0;

                foreach (char c in text)
                {
                    if (char.IsLetter(c))
                    {
                        letters++;
                        if (char.IsUpper(c)) upperCase++;
                        if (char.IsLower(c)) lowerCase++;
                    }
                    else if (char.IsDigit(c)) digits++;
                    else if (char.IsPunctuation(c)) punctuation++;
                    else if (!char.IsWhiteSpace(c)) other++;
                }

                // Добавляем элементы статистики
                if (letters > 0)
                {
                    stats.Add(new StatItem($"Буквы: {letters:N0}", Colors.LightBlue));
                    if (upperCase > 0) stats.Add(new StatItem($"Заглавные: {upperCase:N0}", Colors.LightSkyBlue));
                    if (lowerCase > 0) stats.Add(new StatItem($"Строчные: {lowerCase:N0}", Colors.LightSteelBlue));
                }
                if (digits > 0) stats.Add(new StatItem($"Цифры: {digits:N0}", Colors.LightGreen));
                if (punctuation > 0) stats.Add(new StatItem($"Знаки препинания: {punctuation:N0}", Colors.LightYellow));
                if (other > 0) stats.Add(new StatItem($"Прочие символы: {other:N0}", Colors.LightGray));

                // Статистика по длине слов
                var wordLengths = GetWordLengths(text);
                if (wordLengths.Count > 0)
                {
                    stats.Add(new StatItem($"Средняя длина слова: {wordLengths.Average():F1} симв.", Colors.LightCoral));
                    stats.Add(new StatItem($"Самое длинное слово: {wordLengths.Max()} симв.", Colors.LightPink));
                }

                // Дополнительная статистика
                int nonSpaceChars = text.Length - CountSpaces(text);
                if (nonSpaceChars > 0)
                {
                    stats.Add(new StatItem($"Символов без пробелов: {nonSpaceChars:N0}", Colors.LightSeaGreen));
                }

                //double charsPerWord = wordCount > 0 ? (double)nonSpaceChars / wordCount : 0;
                //stats.Add(new StatItem($"Символов на слово: {charsPerWord:F1}", Colors.LightSalmon));

                // Плотность текста
                if (text.Length > 0)
                {
                    double spaceDensity = (double)CountSpaces(text) / text.Length * 100;
                    stats.Add(new StatItem($"Плотность пробелов: {spaceDensity:F1}%", Colors.Plum));
                }
            }
            else
            {
                stats.Add(new StatItem("Введите текст для анализа", Colors.LightGray));
            }

            DetailedStatsItemsControl.ItemsSource = stats;
        }

        private List<int> GetWordLengths(string text)
        {
            var lengths = new List<int>();

            if (string.IsNullOrWhiteSpace(text))
                return lengths;

            // Используем регулярное выражение для более точного разделения на слова
            var words = Regex.Matches(text, @"[\p{L}0-9]+");

            foreach (Match word in words)
            {
                lengths.Add(word.Length);
            }

            return lengths;
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            InputTextBox.Clear();
            InputTextBox.Focus();
        }

        private void PasteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Clipboard.ContainsText())
                {
                    string clipboardText = Clipboard.GetText();
                    InputTextBox.Text = clipboardText;
                }
                else
                {
                    MessageBox.Show("Буфер обмена не содержит текста", "Информация",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при вставке текста: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SampleTextButton_Click(object sender, RoutedEventArgs e)
        {
            string sampleText = @"Привет! Это пример текста для тестирования счетчика.

Данное приложение подсчитывает:
- Общее количество символов: 123
- Количество слов в тексте
- Число строк и пробелов
- И много другой полезной статистики!

Попробуйте ввести свой текст и посмотреть, как работает анализ в реальном времени.";

            InputTextBox.Text = sampleText;
        }
    }

    public class StatItem
    {
        public string Text { get; set; }
        public Brush Color { get; set; }

        public StatItem(string text, Color color)
        {
            Text = text;
            Color = new SolidColorBrush(color);
        }
    }
}
