using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Text.Json.Serialization;

namespace University
{
    public partial class SearchInputForm : Form
    {
        private List<Student> students;
        private string jsonFilePath = "students.json";
        private List<Student> lastSearchResult = new List<Student>();
        public static List<Student> SearchResults = new List<Student>();

        public SearchInputForm()
        {
            InitializeComponent();
            LoadStudentsFromJson();
            SetupDynamicSearch();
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

        private void LoadStudentsFromJson()
        {
            try
            {
                if (File.Exists(jsonFilePath))
                {
                    string json = File.ReadAllText(jsonFilePath, Encoding.UTF8);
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
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка загрузки",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void SetupDynamicSearch()
        {
            textBoxInput.TextChanged += (sender, e) => PerformSearch();
        }

        private void PerformSearch()
        {
            if (students == null || students.Count == 0) return;
            lastSearchResult.Clear();

            string searchPattern = textBoxInput.Text.Trim();

            if (string.IsNullOrEmpty(searchPattern))
            {
                textBoxResult.Text = "Введите поисковый запрос...";
                return;
            }

            try
            {
                var regex = new Regex(searchPattern, RegexOptions.IgnoreCase);
                var results = new StringBuilder();

                foreach (var student in students)
                {
                    bool matchFound =
                        regex.IsMatch(student.FirstName) ||
                        regex.IsMatch(student.LastName) ||
                        regex.IsMatch(student.Patronymic) ||
                        regex.IsMatch(student.Group);

                    if (matchFound)
                    {
                        results.AppendLine($"ФИО: {student.LastName} {student.FirstName} {student.Patronymic}");
                        results.AppendLine($"Курс: {student.Course}");
                        results.AppendLine($"Группа: {student.Group}");
                        results.AppendLine($"Средний балл: {student.AverageScore}");
                        results.AppendLine("-----------------------------------------------------------------");

                        lastSearchResult.Add(student);
                    }
                }

                textBoxResult.Text = results.Length > 0
                    ? results.ToString()
                    : "Совпадений не найдено";
            }
            catch (ArgumentException ex)
            {
                textBoxResult.Text = $"Ошибка в регулярном выражении: {ex.Message}";
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            SearchResults = lastSearchResult;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
