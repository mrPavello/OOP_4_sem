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
    public partial class ReplaceSubstringForm : Form
    {
        public string oldValue {  get; set; }
        public string newValue { get; set; }

        public ReplaceSubstringForm()
        {
            InitializeComponent();
            oldValue = "";
            newValue = "";
        }

        private void okBtn_Click(object sender, EventArgs e)
        {
            oldValue = valueTextBox.Text;
            newValue = newValueTextBox.Text;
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
