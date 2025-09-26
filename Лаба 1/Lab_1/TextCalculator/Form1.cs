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
    public partial class TextCalculator : Form
    {
        private ICalculator calculator;

        public TextCalculator()
        {
            InitializeComponent();
            calculator = new Calculator();
        }

        private void substringReplacement_Click(object sender, EventArgs e)
        {
            try
            {
                using(ReplaceSubstringForm replaceForm = new ReplaceSubstringForm())
                {
                    if (replaceForm.ShowDialog() == DialogResult.OK)
                    {
                        string inputText = inputTextBox.Text;
                        string oldText = replaceForm.oldValue;
                        string newText = replaceForm.newValue;
                        outputTextBox.Text = calculator.ReplaceSubstring(inputText, oldText, newText);
                    }
                }
            }
            catch (Exception ex)
            {
                errorLabel.Text = "Ошибка: " + ex.Message;
            }
            finally
            {
                errorLabel.Text = "";
            }
        }

        private void deletingSubstrings_Click(object sender, EventArgs e)
        {
            try
            {
                using (DeleteSubstringsForm deleteForm = new DeleteSubstringsForm())
                {
                    if (deleteForm.ShowDialog() == DialogResult.OK)
                    {
                        string inputText = inputTextBox.Text;
                        List<string> strings = deleteForm.strings;
                        outputTextBox.Text = calculator.DeleteSubstrings(inputText, strings);
                    }
                }
            }
            catch (Exception ex)
            {
                errorLabel.Text = "Ошибка: " + ex.Message;
            }
            finally
            {
                errorLabel.Text = "";
            }
        }

        private void getSymbolByIndex_Click(object sender, EventArgs e)
        {
            try
            {
                using (GetSymbolByIndexForm symbolForm = new GetSymbolByIndexForm())
                {
                    if (symbolForm.ShowDialog() == DialogResult.OK)
                    {
                        string inputText = inputTextBox.Text;
                        int index = symbolForm.Index;
                        outputTextBox.Text = calculator.GetSymbolByIndex(inputText, index).ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                errorLabel.Text = "Ошибка: " + ex.Message;
            }
            finally
            {
                errorLabel.Text = "";
            }
        }

        private void lengthString_Click(object sender, EventArgs e)
        {
            try
            {
                string inputText = inputTextBox.Text;
                outputTextBox.Text = calculator.GetLength(inputText).ToString();
            }
            catch (Exception ex)
            {
                errorLabel.Text = "Ошибка: " + ex.Message;
            }
            finally
            {
                errorLabel.Text = "";
            }
        }

        private void numberOfVowels_Click(object sender, EventArgs e)
        {
            try
            {
                string inputText = inputTextBox.Text;
                outputTextBox.Text = calculator.GetVowelsCount(inputText).ToString();
            }
            catch (Exception ex)
            {
                errorLabel.Text = "Ошибка: " + ex.Message;
            }
            finally
            {
                errorLabel.Text = "";
            }
        }

        private void numberOfConsents_Click(object sender, EventArgs e)
        {
            try
            {
                string inputText = inputTextBox.Text;
                outputTextBox.Text = calculator.GetConsentsCount(inputText).ToString();
            }
            catch (Exception ex)
            {
                errorLabel.Text = "Ошибка: " + ex.Message;
            }
            finally
            {
                errorLabel.Text = "";
            }
        }

        private void numberOfSentences_Click(object sender, EventArgs e)
        {
            try
            {
                string inputText = inputTextBox.Text;
                outputTextBox.Text = calculator.GetSentencesCount(inputText).ToString();
            }
            catch (Exception ex)
            {
                errorLabel.Text = "Ошибка: " + ex.Message;
            }
            finally
            {
                errorLabel.Text = "";
            }
        }

        private void numberOfWordsInString_Click(object sender, EventArgs e)
        {
            try
            {
                string inputText = inputTextBox.Text;
                outputTextBox.Text = calculator.GetWordsCount(inputText).ToString();
            }
            catch (Exception ex)
            {
                errorLabel.Text = "Ошибка: " + ex.Message;
            }
            finally
            {
                errorLabel.Text = "";
            }
        }
    }
}
