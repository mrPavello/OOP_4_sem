using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace University
{
    internal class ClearFileCommand : ICommand
    {
        private UniversityForm form;
        private string backupFilePath;
        private string filePath;

        public string Description => "Очистка файла с данными";

        public ClearFileCommand(UniversityForm form)
        {
            this.form = form;
            this.filePath = "students.json";
            this.backupFilePath = Path.GetTempFileName();

            // Создаем резервную копию файла
            if (File.Exists(filePath))
            {
                File.Copy(filePath, backupFilePath, true);
            }
        }

        public void Execute()
        {
            if (File.Exists(filePath))
            {
                File.WriteAllText(filePath, string.Empty);
                MessageBox.Show($"Файл {filePath} успешно очищен...", "Уведомление",
                   MessageBoxButtons.OK, MessageBoxIcon.Information);

                form.GetObjectCountFromFile();
            }
            else
            {
                MessageBox.Show($"Файл {filePath} не найден...", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        ~ClearFileCommand()
        {
            // Удаляем временный файл при уничтожении объекта
            if (File.Exists(backupFilePath))
            {
                File.Delete(backupFilePath);
            }
        }
    }
}
