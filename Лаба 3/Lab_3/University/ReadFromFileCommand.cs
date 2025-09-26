using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace University
{
    internal class ReadFromFileCommand : ICommand
    {
        private UniversityForm form;
        private string previousContent;
        private string filePath;

        public string Description => "Чтение данных из файла";

        public ReadFromFileCommand(UniversityForm form)
        {
            this.form = form;
            this.filePath = "students.json";
            this.previousContent = form.textBoxInfo.Text;
        }

        public void Execute()
        {
            try
            {
                string jsonContent = File.ReadAllText(filePath, Encoding.UTF8);

                if (jsonContent != "")
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new DateOnlyConverter() }
                    };

                    List<Student> students = JsonSerializer.Deserialize<List<Student>>(jsonContent, options);

                    StringBuilder sb = new StringBuilder();

                    foreach (var student in students)
                    {
                        sb.AppendLine("=== Информация о студенте ===");
                        sb.AppendLine($"ФИО: {student.LastName} {student.FirstName} {student.Patronymic}");
                        sb.AppendLine($"Факультет: {student.Faculty}");
                        sb.AppendLine($"Специальность: {student.Specialization}");
                        sb.AppendLine($"Дата рождения: {student.BirthDate}");
                        sb.AppendLine($"Курс: {student.Course}");
                        sb.AppendLine($"Группа: {student.Group}");
                        sb.AppendLine($"Средний балл: {student.AverageScore}");
                        sb.AppendLine($"Пол: {student.Sex}");
                        sb.AppendLine($"Адрес: {student.Address}");
                        sb.AppendLine($"Примечания: {(string.IsNullOrEmpty(student.Notes) ? "нет" : student.Notes)}");
                        sb.AppendLine($"Стоимость обучения: {student.TuitionFee} BYN");

                        // Информация о месте работы
                        if (student.PlaceOfWork != null)
                        {
                            sb.AppendLine("\nМесто работы:");
                            sb.AppendLine($"Компания: {student.PlaceOfWork.Company}");
                            sb.AppendLine($"Должность: {student.PlaceOfWork.Post}");
                            sb.AppendLine($"Стаж: {student.PlaceOfWork.Experience}");
                            sb.AppendLine($"Зарплата: {student.PlaceOfWork.Salary}");
                        }

                        sb.AppendLine("\n"); // Разделитель между студентами
                    }

                    form.textBoxInfo.Text = sb.ToString();
                }
                else
                {
                    form.textBoxInfo.Text = "Файл пуст...";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при чтении: {ex.Message}", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Undo()
        {
            form.textBoxInfo.Text = previousContent;
        }

        public void Redo()
        {
            Execute();
        }
    }
}
