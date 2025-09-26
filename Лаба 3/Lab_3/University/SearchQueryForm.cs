using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace University
{
    public partial class SearchQueryForm : Form
    {
        private List<Student> students;
        private string jsonFilePath = "students.json";
        private List<Student> searchResults = new List<Student>();
        private List<Student> lastSearchResult = new List<Student>();
        public static List<Student> SearchResults = new List<Student>();

        public SearchQueryForm()
        {
            InitializeComponent();
            LoadStudentsFromJson();
            SetupDynamicSearch();
        }

        private void LoadStudentsFromJson()
        {
            try
            {
                if (File.Exists(jsonFilePath))
                {
                    string json = File.ReadAllText(jsonFilePath);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new DateOnlyConverter() }
                    };
                    students = JsonSerializer.Deserialize<List<Student>>(json, options) ?? new List<Student>();
                }
                else
                {
                    MessageBox.Show("Файл students.json не найден", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDynamicSearch()
        {
            textBoxInput.TextChanged += (sender, e) => PerformSearch();
            comboBoxGroup.TextChanged += (sender, e) => PerformSearch();
            comboBoxCourse.TextChanged += (sender, e) => PerformSearch();
            comboBoxFaculty.TextChanged += (sender, e) => PerformSearch();
            comboBoxSpecialization.TextChanged += (sender, e) => PerformSearch();
        }

        private bool MatchesSearchCriteria(Student s, Regex regex,
            bool searchFirstName, bool searchLastName, bool searchPatronymic)
        {
            // Если ни один чекбокс не отмечен - ищем по всем полям ФИО
            if (!searchFirstName && !searchLastName && !searchPatronymic)
            {
                return regex.IsMatch(s.FirstName) ||
                       regex.IsMatch(s.LastName) ||
                       regex.IsMatch(s.Patronymic);
            }

            // Иначе проверяем только отмеченные поля
            bool matches = false;

            if (searchFirstName) matches = matches || regex.IsMatch(s.FirstName);
            if (searchLastName) matches = matches || regex.IsMatch(s.LastName);
            if (searchPatronymic) matches = matches || regex.IsMatch(s.Patronymic);

            return matches;
        }

        private void PerformSearch()
        {
            if (students == null || students.Count == 0)
            {
                textBoxResult.Text = "Нет данных для поиска";
                return;
            }
            lastSearchResult.Clear();

            string searchPattern = textBoxInput.Text.Trim();
            bool searchFirstName = checkBoxFirstName.Checked;
            bool searchLastName = checkBoxLastName.Checked;
            bool searchPatronymic = checkBoxPatronymic.Checked;

            // Получаем значения фильтров
            string selectedGroup = comboBoxGroup.SelectedItem?.ToString();
            string selectedCourse = comboBoxCourse.SelectedItem?.ToString();
            string selectedFaculty = comboBoxFaculty.SelectedItem?.ToString();
            string selectedSpecialization = comboBoxSpecialization.SelectedItem?.ToString();

            try
            {
                // Если нет критериев поиска - показываем всех студентов
                if (string.IsNullOrEmpty(searchPattern) &&
                    string.IsNullOrEmpty(selectedGroup) &&
                    string.IsNullOrEmpty(selectedCourse) &&
                    string.IsNullOrEmpty(selectedFaculty) &&
                    string.IsNullOrEmpty(selectedSpecialization) &&
                    !searchFirstName && !searchLastName && !searchPatronymic)
                {
                    ShowAllStudents();
                    return;
                }

                Regex regex = !string.IsNullOrEmpty(searchPattern)
                    ? new Regex(Regex.Escape(searchPattern), RegexOptions.IgnoreCase)
                    : null;

                searchResults = students.Where(s =>
                {
                    // Проверка по текстовому поиску
                    bool matchesText = regex == null || MatchesSearchCriteria(s, regex, searchFirstName, searchLastName, searchPatronymic);

                    // Проверка по фильтрам (выпадающие списки)
                    bool matchesFilters = (selectedGroup == null || s.Group == selectedGroup) &&
                                        (selectedCourse == null || s.Course == selectedCourse) &&
                                        (selectedFaculty == null || s.Faculty == selectedFaculty) &&
                                        (selectedSpecialization == null || s.Specialization == selectedSpecialization);

                    return matchesText && matchesFilters;
                }).ToList();

                DisplaySearchResults();
            }
            catch (ArgumentException ex)
            {
                textBoxResult.Text = $"Ошибка в поисковом запросе: {ex.Message}";
            }
        }

        private void ShowAllStudents()
        {
            searchResults = students.Take(100).ToList();
            DisplaySearchResults();
        }

        private void DisplaySearchResults()
        {
            if (searchResults.Count == 0)
            {
                textBoxResult.Text = "Нет результатов, соответствующих критериям поиска";
                return;
            }

            var sb = new StringBuilder();
            foreach (var student in searchResults)
            {
                sb.AppendLine($"ФИО: {student.LastName} {student.FirstName} {student.Patronymic}");
                sb.AppendLine($"Дата рождения: {student.BirthDate:dd-MM-yyyy}");
                sb.AppendLine($"Факультет: {student.Faculty}");
                sb.AppendLine($"Специальность: {student.Specialization}");
                sb.AppendLine($"Курс: {student.Course}");
                sb.AppendLine($"Группа: {student.Group}");

                if (student.PlaceOfWork != null)
                {
                    sb.AppendLine($"Место работы: {student.PlaceOfWork.Company}");
                    sb.AppendLine($"Должность: {student.PlaceOfWork.Post}");
                }
                sb.AppendLine("----------------------------------");

                lastSearchResult.Add(student);
            }

            textBoxResult.Text = sb.ToString();
            
        }


        public class DateOnlyConverter : JsonConverter<DateTime>
        {
            private const string DateFormat = "dd-MM-yyyy";

            public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                return DateTime.ParseExact(reader.GetString(), DateFormat, null);
            }

            public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
            {
                writer.WriteStringValue(value.ToString(DateFormat));
            }
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            SearchResults = lastSearchResult;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}