using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace University
{
    public partial class StudentForm : Form
    {
        public Student student {  get; set; }

        public StudentForm()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            student = new Student
            {
                FirstName = textBoxFirstName.Text,
                LastName = textBoxLastName.Text,
                Patronymic = textBoxPatronymic.Text,
                Faculty = comboBoxFaculty.Text,
                Specialization = comboBoxSpecialization.Text,
                BirthDate = dateTimePicker1.Value,
                Course = comboBoxCourse.Text,
                Group = comboBoxGroup.Text,
                AverageScore = textBoxAverageScore.Text,
                Sex = radioButtonMale.Checked ? radioButtonMale.Text : radioButtonFemale.Text,
                Address = textBoxAddress.Text,
                Notes = textBoxNotes.Text,
                TuitionFee = numericUpDownTuitionFee.Value,
                PlaceOfWork = new Work
                {
                    Company = textBoxCompany.Text,
                    Post = textBoxPost.Text,
                    Experience = textBoxExperience.Text,
                    Salary = textBoxSalary.Text,
                }
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void textBoxFirstName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxFirstName.Text))
            {
                errorProvider1.SetError(textBoxFirstName, "Поле не может быть пустым.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(textBoxFirstName, "");
            }

        }

        private void textBoxFirstName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
                errorProvider1.SetError(textBoxFirstName, "Недопустимый символ.");
            }
            else
            {
                errorProvider1.SetError(textBoxFirstName, "");
            }
        }

        private void textBoxLastName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxLastName.Text))
            {
                errorProvider1.SetError(textBoxLastName, "Поле не может быть пустым.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(textBoxLastName, "");
            }
        }

        private void textBoxLastName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
                errorProvider1.SetError(textBoxLastName, "Недопустимый символ.");
            }
            else
            {
                errorProvider1.SetError(textBoxLastName, "");
            }
        }

        private void textBoxPatronymic_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxPatronymic.Text))
            {
                errorProvider1.SetError(textBoxPatronymic, "Поле не может быть пустым.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(textBoxPatronymic, "");
            }
        }

        private void textBoxPatronymic_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
                errorProvider1.SetError(textBoxPatronymic, "Недопустимый символ.");
            }
            else
            {
                errorProvider1.SetError(textBoxPatronymic, "");
            }
        }

        private void textBoxAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxAddress.Text))
            {
                errorProvider1.SetError(textBoxAddress, "Поле не может быть пустым.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(textBoxAddress, "");
            }
        }

        private void comboBoxFaculty_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(comboBoxFaculty.Text))
            {
                errorProvider1.SetError(comboBoxFaculty, "Поле не может быть пустым.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(comboBoxFaculty, "");
            }
        }

        private void comboBoxSpecialization_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(comboBoxSpecialization.Text))
            {
                errorProvider1.SetError(comboBoxSpecialization, "Поле не может быть пустым.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(comboBoxSpecialization, "");
            }
        }

        private void comboBoxCourse_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(comboBoxCourse.Text))
            {
                errorProvider1.SetError(comboBoxCourse, "Поле не может быть пустым.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(comboBoxCourse, "");
            }
        }

        private void comboBoxGroup_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(comboBoxGroup.Text))
            {
                errorProvider1.SetError(comboBoxGroup, "Поле не может быть пустым.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(comboBoxGroup, "");
            }
        }

        private void textBoxAverageScore_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if ((e.KeyChar == ',' || e.KeyChar == '.') && (textBoxAverageScore.Text.Contains(",") || textBoxAverageScore.Text.Contains(".")))
            {
                e.Handled = true;
            }
        }
    }
}
