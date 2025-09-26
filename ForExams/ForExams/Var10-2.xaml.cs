using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ForExams
{
    /// <summary>
    /// Логика взаимодействия для Var10_2.xaml
    /// </summary>
    public partial class Var10_2 : Window
    {
        private Dictionary<string, List<InfoItem>> data;
        public Var10_2()
        {
            InitializeComponent();
            InitializeData();
            UpdateSelectionCount();
        }

        private void InitializeData()
        {
            data = new Dictionary<string, List<InfoItem>>
            {
                ["Фильмы"] = new List<InfoItem>
                {
                    new InfoItem("Крестный отец", "Фрэнсис Форд Коппола", "1972", "⭐️⭐️⭐️⭐️⭐️"),
                    new InfoItem("Побег из Шоушенка", "Фрэнк Дарабонт", "1994", "⭐️⭐️⭐️⭐️⭐️"),
                    new InfoItem("Форрест Гамп", "Роберт Земекис", "1994", "⭐️⭐️⭐️⭐️⭐️"),
                    new InfoItem("Начало", "Кристофер Нолан", "2010", "⭐️⭐️⭐️⭐️⭐️"),
                    new InfoItem("Криминальное чтиво", "Квентин Тарантино", "1994", "⭐️⭐️⭐️⭐️⭐️")
                },
                ["Книги"] = new List<InfoItem>
                {
                    new InfoItem("1984", "Джордж Оруэлл", "1949", "Антиутопия"),
                    new InfoItem("Мастер и Маргарита", "Михаил Булгаков", "1966", "Мистика"),
                    new InfoItem("Преступление и наказание", "Федор Достоевский", "1866", "Классика"),
                    new InfoItem("Гарри Поттер", "Джоан Роулинг", "1997-2007", "Фэнтези"),
                    new InfoItem("Война и мир", "Лев Толстой", "1869", "Роман-эпопея")
                },
                ["Музыка"] = new List<InfoItem>
                {
                    new InfoItem("Bohemian Rhapsody", "Queen", "1975", "Рок"),
                    new InfoItem("Imagine", "John Lennon", "1971", "Поп"),
                    new InfoItem("Thriller", "Michael Jackson", "1982", "Поп"),
                    new InfoItem("The Dark Side of the Moon", "Pink Floyd", "1973", "Прогрессив-рок"),
                    new InfoItem("Like a Rolling Stone", "Bob Dylan", "1965", "Фолк-рок")
                },
                ["Игры"] = new List<InfoItem>
                {
                    new InfoItem("The Witcher 3: Wild Hunt", "CD Projekt Red", "2015", "RPG"),
                    new InfoItem("The Last of Us", "Naughty Dog", "2013", "Экшен"),
                    new InfoItem("Red Dead Redemption 2", "Rockstar Games", "2018", "Приключения"),
                    new InfoItem("Portal 2", "Valve", "2011", "Головоломка"),
                    new InfoItem("Cyberpunk 2077", "CD Projekt Red", "2020", "RPG")
                },
                ["Спорт"] = new List<InfoItem>
                {
                    new InfoItem("Футбол", "Командный вид спорта", "1863", "11 игроков"),
                    new InfoItem("Баскетбол", "Командная игра с мячом", "1891", "5 игроков"),
                    new InfoItem("Теннис", "Ракеточный вид спорта", "1873", "Одиночный/парный"),
                    new InfoItem("Плавание", "Водный вид спорта", "1837", "Разные стили"),
                    new InfoItem("Шахматы", "Настольная игра", "VI век", "Интеллектуальный спорт")
                }
            };
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            UpdateDisplay();
            UpdateSelectionCount();
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            UpdateDisplay();
            UpdateSelectionCount();
        }

        private void UpdateSelectionCount()
        {
            int count = 0;
            if (MoviesCheckBox.IsChecked == true) count++;
            if (BooksCheckBox.IsChecked == true) count++;
            if (MusicCheckBox.IsChecked == true) count++;
            if (GamesCheckBox.IsChecked == true) count++;
            if (SportsCheckBox.IsChecked == true) count++;

            SelectedCountText.Text = $"{count} категорий";
            SelectedCountText.Foreground = count > 0 ? Brushes.Green : Brushes.Blue;
        }

        private void UpdateDisplay()
        {
            InfoContentPanel.Children.Clear();

            var selectedCategories = new List<string>();

            if (MoviesCheckBox.IsChecked == true) selectedCategories.Add("Фильмы");
            if (BooksCheckBox.IsChecked == true) selectedCategories.Add("Книги");
            if (MusicCheckBox.IsChecked == true) selectedCategories.Add("Музыка");
            if (GamesCheckBox.IsChecked == true) selectedCategories.Add("Игры");
            if (SportsCheckBox.IsChecked == true) selectedCategories.Add("Спорт");

            if (selectedCategories.Count == 0)
            {
                InfoTitleText.Text = "Выберите категории для просмотра информации";
                return;
            }

            InfoTitleText.Text = $"Выбранные категории: {string.Join(", ", selectedCategories)}";

            foreach (var category in selectedCategories)
            {
                // Заголовок категории
                var categoryHeader = new TextBlock
                {
                    Text = $"🎯 {category}",
                    FontSize = 18,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.DarkSlateBlue,
                    Margin = new Thickness(0, 10, 0, 10),
                    TextDecorations = System.Windows.TextDecorations.Underline
                };
                InfoContentPanel.Children.Add(categoryHeader);

                // Элементы категории
                if (data.ContainsKey(category))
                {
                    foreach (var item in data[category])
                    {
                        var itemPanel = new StackPanel
                        {
                            Margin = new Thickness(10, 5, 10, 10),
                            Background = Brushes.LightYellow,

                        };

                        var nameText = new TextBlock
                        {
                            Text = $"📌 {item.Name}",
                            FontSize = 14,
                            FontWeight = FontWeights.Bold,
                            Foreground = Brushes.DarkRed
                        };

                        var authorText = new TextBlock
                        {
                            Text = $"👤 Автор/Создатель: {item.Author}",
                            FontSize = 12,
                            Margin = new Thickness(0, 2, 0, 0)
                        };

                        var yearText = new TextBlock
                        {
                            Text = $"📅 Год: {item.Year}",
                            FontSize = 12,
                            Margin = new Thickness(0, 2, 0, 0)
                        };

                        var detailsText = new TextBlock
                        {
                            Text = $"ℹ️ {item.Details}",
                            FontSize = 12,
                            Margin = new Thickness(0, 2, 0, 0),
                            FontStyle = FontStyles.Italic
                        };

                        itemPanel.Children.Add(nameText);
                        itemPanel.Children.Add(authorText);
                        itemPanel.Children.Add(yearText);
                        itemPanel.Children.Add(detailsText);

                        InfoContentPanel.Children.Add(itemPanel);
                    }
                }

                // Разделитель между категориями
                if (selectedCategories.IndexOf(category) < selectedCategories.Count - 1)
                {
                    InfoContentPanel.Children.Add(new Separator
                    {
                        Margin = new Thickness(0, 10, 0, 10),
                        Background = Brushes.Gray
                    });
                }
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            MoviesCheckBox.IsChecked = false;
            BooksCheckBox.IsChecked = false;
            MusicCheckBox.IsChecked = false;
            GamesCheckBox.IsChecked = false;
            SportsCheckBox.IsChecked = false;

            UpdateDisplay();
            UpdateSelectionCount();
        }
    }

    public class InfoItem
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public string Year { get; set; }
        public string Details { get; set; }

        public InfoItem(string name, string author, string year, string details)
        {
            Name = name;
            Author = author;
            Year = year;
            Details = details;
        }
    }
}

