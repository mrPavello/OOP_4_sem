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
    public partial class GetSymbolByIndexForm : Form
    {
        public int Index {  get; set; }

        public GetSymbolByIndexForm()
        {
            InitializeComponent();
            Index = -1;
        }

        private void okBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(inputTextBox.Text))
            {
                MessageBox.Show("Введите текст для обработки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Index = Convert.ToInt32(inputTextBox.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Неверный формат индекса.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
