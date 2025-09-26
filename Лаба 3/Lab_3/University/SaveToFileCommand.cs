using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace University
{
    internal class SaveToFileCommand : ICommand
    {
        private UniversityForm form;
        private string backupFilePath;
        private string filePath;
        private List<Student> students;
        public string Description => "Сохранение данных в файл";

        public SaveToFileCommand(UniversityForm form, ref List<Student> students)
        {
            this.form = form;
            this.filePath = "students.json";
            this.backupFilePath = Path.GetTempFileName();
            this.students = students;

            // Создаем резервную копию файла
            if (File.Exists(filePath))
            {
                File.Copy(filePath, backupFilePath, true);
            }
        }

        public async void Execute()
        {            
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                    Converters = { new DateOnlyConverter() }
                };

                List<Student> existingStudents = new List<Student>();

                if (File.Exists(filePath) && File.ReadAllText(filePath) != "")
                {
                    using (FileStream readStream = new FileStream(filePath, FileMode.Open))
                    {
                        existingStudents = await JsonSerializer.DeserializeAsync<List<Student>>(readStream, options)
                                         ?? new List<Student>();
                    }
                }

                var mergedStudents = existingStudents.Union(students).ToList();

                using (FileStream writeStream = new FileStream(filePath, FileMode.Create))
                {
                    await JsonSerializer.SerializeAsync(writeStream, mergedStudents, options);
                }

                students = mergedStudents;

                MessageBox.Show($"Данные успешно сохранены. Всего записей: {mergedStudents.Count}", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Undo()
        {
            if (File.Exists(backupFilePath))
            {
                File.Copy(backupFilePath, filePath, true);
                File.Delete(backupFilePath);
            }
            form.GetObjectCountFromFile();
        }

        public void Redo()
        {
            Execute();
        }

        ~SaveToFileCommand()
        {
            // Удаляем временный файл при уничтожении объекта
            if (File.Exists(backupFilePath))
            {
                File.Delete(backupFilePath);
            }
        }

    }
}
