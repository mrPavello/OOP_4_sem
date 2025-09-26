using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ForExams
{
    /// <summary>
    /// Логика взаимодействия для Var7_2.xaml
    /// </summary>
    public partial class Var7_2 : Window
    {
        private List<ColorInfo> colors;
        private Random random;

        public Var7_2()
        {
            InitializeComponent();
            random = new Random();
            InitializeColors();
            InitializeFontFamilies();
            InitializeFontSizes();
            SetDefaultSelections();
        }

        public class ColorInfo
        {
            public string Name { get; set; }
            public Brush ColorBrush { get; set; }
            public Color Color { get; set; }

            public ColorInfo(string name, Color color)
            {
                Name = name;
                Color = color;
                ColorBrush = new SolidColorBrush(color);
            }
        }

        private void InitializeColors()
        {
            colors = new List<ColorInfo>
            {
                new ColorInfo("Белый", Colors.White),
                new ColorInfo("Черный", Colors.Black),
                new ColorInfo("Красный", Colors.Red),
                new ColorInfo("Зеленый", Colors.Green),
                new ColorInfo("Синий", Colors.Blue),
                new ColorInfo("Желтый", Colors.Yellow),
                new ColorInfo("Фиолетовый", Colors.Purple),
                new ColorInfo("Оранжевый", Colors.Orange),
                new ColorInfo("Розовый", Colors.Pink),
                new ColorInfo("Голубой", Colors.LightBlue),
                new ColorInfo("Серый", Colors.Gray),
                new ColorInfo("Коричневый", Colors.Brown),
                new ColorInfo("Бирюзовый", Colors.Turquoise),
                new ColorInfo("Золотой", Colors.Gold),
                new ColorInfo("Темно-синий", Colors.DarkBlue),
                new ColorInfo("Темно-красный", Colors.DarkRed),
                new ColorInfo("Светло-зеленый", Colors.LightGreen),
                new ColorInfo("Темно-зеленый", Colors.DarkGreen)
            };

            BackgroundColorComboBox.ItemsSource = colors;
            ForegroundColorComboBox.ItemsSource = colors;
        }

        private void InitializeFontFamilies()
        {
            var fontFamilies = new List<string>
            {
                "Arial",
                "Times New Roman",
                "Calibri",
                "Verdana",
                "Tahoma",
                "Segoe UI",
                "Courier New",
                "Georgia",
                "Comic Sans MS",
                "Impact",
                "Trebuchet MS",
                "Lucida Sans Unicode"
            };

            FontFamilyComboBox.ItemsSource = fontFamilies;
        }

        private void InitializeFontSizes()
        {
            var fontSizes = new List<int> { 8, 10, 12, 14, 16, 18, 20, 24, 28, 32, 36, 40, 48, 56, 64 };

            FontSizeComboBox.ItemsSource = fontSizes;
        }

        private void SetDefaultSelections()
        {
            // Устанавливаем значения по умолчанию
            BackgroundColorComboBox.SelectedIndex = 0;  // Белый
            ForegroundColorComboBox.SelectedIndex = 1;  // Черный
            FontFamilyComboBox.SelectedIndex = 0;       // Arial
            FontSizeComboBox.SelectedIndex = 4;         // 16

            UpdatePreviews();
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdatePreviews();
        }

        private void FontComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdatePreviews();
        }

        private void UpdatePreviews()
        {
            // Обновляем предпросмотр цвета фона
            if (BackgroundColorComboBox.SelectedItem is ColorInfo bgColor)
            {
                BackgroundColorPreview.Background = bgColor.ColorBrush;

                // Автоматически меняем цвет текста на контрастный для предпросмотра
                var contrastColor = GetContrastColor(bgColor.Color);
                var textBlock = BackgroundColorPreview.Child as TextBlock;
                if (textBlock != null)
                {
                    textBlock.Foreground = new SolidColorBrush(contrastColor);
                }
            }

            // Обновляем предпросмотр цвета текста
            if (ForegroundColorComboBox.SelectedItem is ColorInfo fgColor)
            {
                ForegroundPreviewText.Foreground = fgColor.ColorBrush;
                ForegroundColorPreview.Background = GetContrastBackground(fgColor.Color);
            }

            // Обновляем предпросмотр семейства шрифтов
            if (FontFamilyComboBox.SelectedItem is string fontFamily)
            {
                FontFamilyPreview.FontFamily = new FontFamily(fontFamily);
            }

            // Обновляем предпросмотр размера шрифта
            if (FontSizeComboBox.SelectedItem is int fontSize)
            {
                FontSizePreview.FontSize = fontSize;
                FontSizePreview.Text = $"Размер: {fontSize}pt";
            }
        }

        private Color GetContrastColor(Color backgroundColor)
        {
            // Рассчитываем яркость цвета по формуле
            double luminance = (0.299 * backgroundColor.R + 0.587 * backgroundColor.G + 0.114 * backgroundColor.B) / 255;

            // Возвращаем белый или черный в зависимости от яркости фона
            return luminance > 0.5 ? Colors.Black : Colors.White;
        }

        private Brush GetContrastBackground(Color textColor)
        {
            // Для предпросмотра цвета текста используем контрастный фон
            double luminance = (0.299 * textColor.R + 0.587 * textColor.G + 0.114 * textColor.B) / 255;
            return new SolidColorBrush(luminance > 0.5 ? Colors.Black : Colors.White);
        }

        private void ApplyStyleButton_Click(object sender, RoutedEventArgs e)
        {
            ApplySelectedStyle();
        }

        private void ApplySelectedStyle()
        {
            try
            {
                // Применяем выбранный цвет фона
                if (BackgroundColorComboBox.SelectedItem is ColorInfo bgColor)
                {
                    PreviewTextBlock.Background = bgColor.ColorBrush;
                }

                // Применяем выбранный цвет текста
                if (ForegroundColorComboBox.SelectedItem is ColorInfo fgColor)
                {
                    PreviewTextBlock.Foreground = fgColor.ColorBrush;
                }

                // Применяем выбранное семейство шрифтов
                if (FontFamilyComboBox.SelectedItem is string fontFamily)
                {
                    PreviewTextBlock.FontFamily = new FontFamily(fontFamily);
                }

                // Применяем выбранный размер шрифта
                if (FontSizeComboBox.SelectedItem is int fontSize)
                {
                    PreviewTextBlock.FontSize = fontSize;
                }

                // Показываем сообщение об успехе
                ShowStatusMessage("✅ Стиль успешно применен!", Colors.Green);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при применении стиля: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            // Сбрасываем к стандартным значениям
            PreviewTextBlock.ClearValue(TextBlock.BackgroundProperty);
            PreviewTextBlock.Foreground = Brushes.Black;
            PreviewTextBlock.FontFamily = new FontFamily("Segoe UI");
            PreviewTextBlock.FontSize = 16;

            SetDefaultSelections();
            ShowStatusMessage("🔄 Стиль сброшен к стандартному", Colors.Blue);
        }

        private void RandomStyleButton_Click(object sender, RoutedEventArgs e)
        {
            // Устанавливаем случайные значения
            BackgroundColorComboBox.SelectedIndex = random.Next(colors.Count);
            ForegroundColorComboBox.SelectedIndex = random.Next(colors.Count);
            FontFamilyComboBox.SelectedIndex = random.Next(FontFamilyComboBox.Items.Count);
            FontSizeComboBox.SelectedIndex = random.Next(FontSizeComboBox.Items.Count);

            ApplySelectedStyle();
            ShowStatusMessage("🎲 Применен случайный стиль!", Colors.Purple);
        }

        private void ShowStatusMessage(string message, Color color)
        {
            // Можно добавить статус бар или временное сообщение
            MessageBox.Show(message, "Статус", MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        // Автоматическое применение стиля при двойном клике на ComboBox
        private void ComboBox_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ApplySelectedStyle();
        }
    }
}

