using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TextCalculator
{
    public partial class DeleteSubstringsForm : Form
    {
        public List<string> strings;

        public DeleteSubstringsForm()
        {
            InitializeComponent();
        }

        private void okBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(inputTextBox.Text))
            {
                MessageBox.Show("Введите текст для обработки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            strings = new List<string>();
            bool flagInQuote = false;
            int countQuotes = 0;
            string substr = "";
            for (int i = 0;  i < inputTextBox.Text.Length; i++)
            {
                if (inputTextBox.Text[i] == '"')
                {
                    countQuotes++;
                    flagInQuote = !flagInQuote; 

                    if (countQuotes % 2 == 0) 
                    {
                        strings.Add(substr);
                        substr = ""; 
                    }
                }
                else if (flagInQuote)
                {
                    substr += inputTextBox.Text[i]; 
                }
            }

            if (countQuotes % 2 != 0)
            {
                MessageBox.Show("Обнаружено нечетное количество кавычек. Проверьте ввод.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                strings.Clear();
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
