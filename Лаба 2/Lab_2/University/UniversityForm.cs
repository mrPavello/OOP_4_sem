using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;

namespace University
{
    public partial class UniversityForm : Form
    {
        private List<Student> students = new List<Student>();

        public UniversityForm()
        {
            InitializeComponent();
        }

        public decimal CalculateBudget()
        {
            return students.Sum(student => student.TuitionFee);
        }

        public void UpdateBudget()
        {
            textBoxBudget.Text = $"{CalculateBudget()}";
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            using (StudentForm studentForm = new StudentForm())
            {
                DialogResult result = studentForm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    students.Add(studentForm.student);
                    UpdateBudget();
                    MessageBox.Show("Студент добавлен.");
                }
            }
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

        private async void btnSaveInFile_Click(object sender, EventArgs e)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true, 
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                    Converters = { new DateOnlyConverter() }
                };

                using (FileStream file = new FileStream("students.json", FileMode.Create))
                {
                    await JsonSerializer.SerializeAsync(file, students, options);
                }
                MessageBox.Show("Успешно сохранено!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void btnReadFile_Click(object sender, EventArgs e)
        {
            try
            {
                string jsonContent = File.ReadAllText("students.json", Encoding.UTF8); 
                textBoxInfo.Text = jsonContent;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при чтении: {ex.Message}");
            }
        }
    }
}
