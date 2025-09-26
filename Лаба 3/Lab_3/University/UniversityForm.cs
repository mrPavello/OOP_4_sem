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
using System.Text.RegularExpressions;
using System.Web;

namespace University
{
    public partial class UniversityForm : Form
    {
        private List<Student> students = new List<Student>();
        private bool isToolBarVisible = true;
        private CommandHistory commandHistory = new CommandHistory();
        private string filePath = "students.json";

        public UniversityForm()
        {
            InitializeComponent();
            UpdateToolBarMenuItems();
            GetObjectCountFromFile();
            UpdateClock();
            UpdateBudget();
            timer1.Tick += timer1_Tick;
            toolStripButtonBack.Enabled = false;
            toolStripButtonForward.Enabled = false;
        }

        public void GetObjectCountFromFile()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var reader = new StreamReader(stream, Encoding.UTF8))
                    {
                        string jsonContent = reader.ReadToEnd();

                        if (!string.IsNullOrWhiteSpace(jsonContent))
                        {
                            var options = new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true,
                                Converters = { new DateOnlyConverter() }
                            };

                            var students = JsonSerializer.Deserialize<List<Student>>(jsonContent, options);
                            labelObjectCount.Text = students?.Count.ToString() ?? "0";
                        }
                        else
                        {
                            labelObjectCount.Text = "0";
                        }
                    }
                }
                else
                {
                    labelObjectCount.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при чтении файла: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdateLastAction()
        {
            labelLastAction.Text = commandHistory.GetLastActionDescription();
        }

        public void UpdateBackFrontButtonStates()
        {
            toolStripButtonBack.Enabled = commandHistory.CanUndo();
            toolStripButtonForward.Enabled = commandHistory.CanRedo();
        }

        private void UpdateClock()
        {
            labelTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        public void UpdateBudget()
        {
            try
            {
                if (File.Exists(filePath))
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

                        textBoxBudget.Text = students.Sum(student => student.TuitionFee).ToString();
                    }
                    else
                    {
                        textBoxBudget.Text = "0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            using (StudentForm studentForm = new StudentForm())
            {
                DialogResult result = studentForm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    var command = new AddStudentCommand(this, studentForm.student, ref students);
                    commandHistory.ExecuteCommand(command);
                    UpdateLastAction();
                    UpdateBackFrontButtonStates();
                }
            }
        }

        public void btnSaveInFile_Click(object sender, EventArgs e)
        {
            var command = new SaveToFileCommand(this, ref students);
            commandHistory.ExecuteCommand(command);
            UpdateLastAction();
            UpdateBackFrontButtonStates();
            GetObjectCountFromFile();
        }

        public void btnReadFile_Click(object sender, EventArgs e)
        {
            var command = new ReadFromFileCommand(this);
            commandHistory.ExecuteCommand(command); 
            UpdateLastAction();
            UpdateBackFrontButtonStates();
            GetObjectCountFromFile();
        }


        private void searchByNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using(SearchInputForm searchForm = new SearchInputForm())
            {
                searchForm.ShowDialog();
            }
        }

        private void queryBuilderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SearchQueryForm searchForm = new SearchQueryForm())
            {
                searchForm.ShowDialog();
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Version 3.0\nDeveloper: R.P.V.", "Данные о программе",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void saveSortResultToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SortForm.lastSortResult.Count == 0)
            {
                MessageBox.Show("Нет результатов для сохранения", "Уведомление",
                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "JSON файлы (*.json)|*.json|Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.Title = "Сохранить результаты поиска";
                saveFileDialog.DefaultExt = "json";
                saveFileDialog.AddExtension = true;
                saveFileDialog.CheckPathExists = true;
                saveFileDialog.OverwritePrompt = true;
                saveFileDialog.FileName = $"Результаты сортировки {DateTime.Now:yyyy-MM-dd}";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string filePath = saveFileDialog.FileName;
                        var options = new JsonSerializerOptions
                        {
                            WriteIndented = true,
                            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                            Converters = { new DateOnlyConverter() }
                        };

                        using (FileStream file = new FileStream(filePath, FileMode.OpenOrCreate))
                        {
                            JsonSerializer.Serialize(file, SortForm.lastSortResult, options);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при сохранении файла:\n{ex.Message}",
                             "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void saveSearchResultToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SearchInputForm.SearchResults.Count == 0 && SearchQueryForm.SearchResults.Count == 0)
            {
                MessageBox.Show("Нет результатов для сохранения", "Уведомление",
                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "JSON файлы (*.json)|*.json|Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.Title = "Сохранить результаты поиска";
                saveFileDialog.DefaultExt = "json";
                saveFileDialog.AddExtension = true;
                saveFileDialog.CheckPathExists = true;
                saveFileDialog.OverwritePrompt = true;
                saveFileDialog.FileName = $"Результаты поиска {DateTime.Now:yyyy-MM-dd}";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string filePath = saveFileDialog.FileName;
                        List<Student> combineResults = SearchInputForm.SearchResults.Concat(SearchQueryForm.SearchResults).ToList();
                        var options = new JsonSerializerOptions
                        {
                            WriteIndented = true,
                            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                            Converters = { new DateOnlyConverter() }
                        };

                        using (FileStream file = new FileStream(filePath, FileMode.OpenOrCreate))
                        {
                            JsonSerializer.Serialize(file, combineResults, options);
                        }
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show($"Ошибка при сохранении файла:\n{ex.Message}",
                             "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void sortToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SortForm sortForm = new SortForm())
            {
                sortForm.ShowDialog();

            }
        }

        private void toolStripButtonSearch_Click(object sender, EventArgs e)
        {
            using (SearchInputForm searchInputForm = new SearchInputForm())
            {
                searchInputForm.ShowDialog();
            }
        }

        private void toolStripButtonSort_Click(object sender, EventArgs e)
        {
            using (SortForm sortForm = new SortForm())
            {
                sortForm.ShowDialog();
            } 
        }

        private void toolStripButtonClear_Click(object sender, EventArgs e)
        {
            var command = new ClearFileCommand(this);
            commandHistory.ExecuteCommand(command);
            UpdateLastAction();
            UpdateBackFrontButtonStates();
            GetObjectCountFromFile();
        }

        private void toolStripButtonDelete_Click(object sender, EventArgs e)
        {
            string filePath = "students.json";
            if (File.Exists(filePath))
            {
                var result = MessageBox.Show(
                        "Удаленный файл невозможно будет восстановить.\nВсе равно удалить?", "Уведомление",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        File.Delete(filePath);
                        labelObjectCount.Text = "0";

                        MessageBox.Show($"Файл {filePath} удалён.", "Уведомление",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении файла:\n{ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    return;
                }
            }
            else
            {
                MessageBox.Show($"Файл {filePath} не найден...", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ToogleToolBarVisibility()
        {
            isToolBarVisible = !isToolBarVisible;
            toolStrip.Visible = isToolBarVisible;
            UpdateToolBarMenuItems();
            GetObjectCountFromFile();
        }

        private void UpdateToolBarMenuItems()
        {
            hideToolStripMenuItem.Visible = isToolBarVisible;
            showToolStripMenuItem.Visible = !isToolBarVisible;

        }

        private void hideToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToogleToolBarVisibility();
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToogleToolBarVisibility();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }

        private void toolStripButtonBack_Click(object sender, EventArgs e)
        {
            commandHistory.Undo();
            UpdateBackFrontButtonStates();
        }

        private void toolStripButtonForward_Click(object sender, EventArgs e)
        {
            commandHistory.Redo();
            UpdateBackFrontButtonStates();
        }
    }
}
