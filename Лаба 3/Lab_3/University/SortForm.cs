using System;
using System.Collections.Generic;
using System.IO;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace University
{
    public partial class SortForm : Form
    {
        private List<Student> students;
        private string jsonFilePath = "students.json";
        private List<Student> sortResults = new List<Student>();
        public static List<Student> lastSortResult = new List<Student>();

        public SortForm()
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
            checkBoxGroup.CheckedChanged += (s, e) => PerformSearch();
            checkBoxSpecialization.CheckedChanged += (s, e) => PerformSearch();
            checkBoxCourse.CheckedChanged += (s, e) => PerformSearch();
            checkBoxGroup.CheckedChanged += (s, e) => PerformSearch();
        }

        private void PerformSearch()
        {
            lastSortResult.Clear();

            IOrderedEnumerable<Student> orderedStudents = students.OrderBy(s => 1);

            if (checkBoxFaculty.Checked)
            {
                orderedStudents = orderedStudents.ThenBy(s => s.Faculty);
            }

            if (checkBoxSpecialization.Checked)
            {
                orderedStudents = orderedStudents.ThenBy(s => s.Specialization);
            }

            if (checkBoxCourse.Checked)
            {
                orderedStudents = orderedStudents.ThenBy(s => s.Course);
            }

            if (checkBoxGroup.Checked)
            {
                orderedStudents = orderedStudents.ThenBy(s => s.Group);
            }

            if (!checkBoxFaculty.Checked &&
                !checkBoxSpecialization.Checked &&
                !checkBoxCourse.Checked &&
                !checkBoxGroup.Checked)
            {
                orderedStudents = students
                    .OrderBy(s => s.LastName)
                    .ThenBy(s => s.FirstName)
                    .ThenBy(s => s.Patronymic);
            }

            sortResults = orderedStudents.ToList();

            DisplaysortResults();
        }

        private void DisplaysortResults()
        {
            if (sortResults.Count == 0)
            {
                textBoxResult.Text = "Нет студентов для отображения";
                return;
            }
            var sb = new StringBuilder();
            foreach (var student in sortResults)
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
            }

            textBoxResult.Text = sb.ToString();
            lastSortResult = new List<Student>(sortResults);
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
            sortResults = lastSortResult;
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
