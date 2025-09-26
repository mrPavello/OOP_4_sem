namespace TextCalculator
{
    partial class TextCalculator
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TextCalculator));
            this.inputTextBox = new System.Windows.Forms.TextBox();
            this.substringReplacement = new System.Windows.Forms.Button();
            this.numberOfWordsInString = new System.Windows.Forms.Button();
            this.numberOfSentences = new System.Windows.Forms.Button();
            this.numberOfConsents = new System.Windows.Forms.Button();
            this.numberOfVowels = new System.Windows.Forms.Button();
            this.lengthString = new System.Windows.Forms.Button();
            this.getSymbolByIndex = new System.Windows.Forms.Button();
            this.deletingSubstrings = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.outputTextBox = new System.Windows.Forms.TextBox();
            this.errorLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // inputTextBox
            // 
            this.inputTextBox.Location = new System.Drawing.Point(10, 10);
            this.inputTextBox.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.inputTextBox.Multiline = true;
            this.inputTextBox.Name = "inputTextBox";
            this.inputTextBox.Size = new System.Drawing.Size(480, 100);
            this.inputTextBox.TabIndex = 0;
            // 
            // substringReplacement
            // 
            this.substringReplacement.Location = new System.Drawing.Point(10, 312);
            this.substringReplacement.Name = "substringReplacement";
            this.substringReplacement.Size = new System.Drawing.Size(240, 30);
            this.substringReplacement.TabIndex = 1;
            this.substringReplacement.Text = "Замена подстроки";
            this.substringReplacement.UseVisualStyleBackColor = true;
            this.substringReplacement.Click += new System.EventHandler(this.substringReplacement_Click);
            // 
            // numberOfWordsInString
            // 
            this.numberOfWordsInString.Location = new System.Drawing.Point(250, 384);
            this.numberOfWordsInString.Name = "numberOfWordsInString";
            this.numberOfWordsInString.Size = new System.Drawing.Size(240, 30);
            this.numberOfWordsInString.TabIndex = 2;
            this.numberOfWordsInString.Text = "Количество слов в строке";
            this.numberOfWordsInString.UseVisualStyleBackColor = true;
            this.numberOfWordsInString.Click += new System.EventHandler(this.numberOfWordsInString_Click);
            // 
            // numberOfSentences
            // 
            this.numberOfSentences.Location = new System.Drawing.Point(250, 348);
            this.numberOfSentences.Name = "numberOfSentences";
            this.numberOfSentences.Size = new System.Drawing.Size(240, 30);
            this.numberOfSentences.TabIndex = 3;
            this.numberOfSentences.Text = "Количество предложений";
            this.numberOfSentences.UseVisualStyleBackColor = true;
            this.numberOfSentences.Click += new System.EventHandler(this.numberOfSentences_Click);
            // 
            // numberOfConsents
            // 
            this.numberOfConsents.Location = new System.Drawing.Point(250, 312);
            this.numberOfConsents.Name = "numberOfConsents";
            this.numberOfConsents.Size = new System.Drawing.Size(240, 30);
            this.numberOfConsents.TabIndex = 4;
            this.numberOfConsents.Text = "Количество согласных";
            this.numberOfConsents.UseVisualStyleBackColor = true;
            this.numberOfConsents.Click += new System.EventHandler(this.numberOfConsents_Click);
            // 
            // numberOfVowels
            // 
            this.numberOfVowels.Location = new System.Drawing.Point(250, 276);
            this.numberOfVowels.Name = "numberOfVowels";
            this.numberOfVowels.Size = new System.Drawing.Size(240, 30);
            this.numberOfVowels.TabIndex = 5;
            this.numberOfVowels.Text = "Количество гласных";
            this.numberOfVowels.UseVisualStyleBackColor = true;
            this.numberOfVowels.Click += new System.EventHandler(this.numberOfVowels_Click);
            // 
            // lengthString
            // 
            this.lengthString.Location = new System.Drawing.Point(10, 385);
            this.lengthString.Name = "lengthString";
            this.lengthString.Size = new System.Drawing.Size(240, 30);
            this.lengthString.TabIndex = 6;
            this.lengthString.Text = "Длина строки";
            this.lengthString.UseVisualStyleBackColor = true;
            this.lengthString.Click += new System.EventHandler(this.lengthString_Click);
            // 
            // getSymbolByIndex
            // 
            this.getSymbolByIndex.Location = new System.Drawing.Point(10, 276);
            this.getSymbolByIndex.Name = "getSymbolByIndex";
            this.getSymbolByIndex.Size = new System.Drawing.Size(240, 30);
            this.getSymbolByIndex.TabIndex = 7;
            this.getSymbolByIndex.Text = "Получение символа по индексу";
            this.getSymbolByIndex.UseVisualStyleBackColor = true;
            this.getSymbolByIndex.Click += new System.EventHandler(this.getSymbolByIndex_Click);
            // 
            // deletingSubstrings
            // 
            this.deletingSubstrings.Location = new System.Drawing.Point(10, 348);
            this.deletingSubstrings.Name = "deletingSubstrings";
            this.deletingSubstrings.Size = new System.Drawing.Size(240, 30);
            this.deletingSubstrings.TabIndex = 8;
            this.deletingSubstrings.Text = "Удаление подстрок";
            this.deletingSubstrings.UseVisualStyleBackColor = true;
            this.deletingSubstrings.Click += new System.EventHandler(this.deletingSubstrings_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 150);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "Результат";
            // 
            // outputTextBox
            // 
            this.outputTextBox.Location = new System.Drawing.Point(10, 181);
            this.outputTextBox.Multiline = true;
            this.outputTextBox.Name = "outputTextBox";
            this.outputTextBox.ReadOnly = true;
            this.outputTextBox.Size = new System.Drawing.Size(480, 65);
            this.outputTextBox.TabIndex = 10;
            // 
            // errorLabel
            // 
            this.errorLabel.AutoSize = true;
            this.errorLabel.Location = new System.Drawing.Point(10, 425);
            this.errorLabel.Name = "errorLabel";
            this.errorLabel.Size = new System.Drawing.Size(16, 16);
            this.errorLabel.TabIndex = 11;
            this.errorLabel.Text = "...";
            // 
            // TextCalculator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(502, 453);
            this.Controls.Add(this.errorLabel);
            this.Controls.Add(this.outputTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.deletingSubstrings);
            this.Controls.Add(this.getSymbolByIndex);
            this.Controls.Add(this.lengthString);
            this.Controls.Add(this.numberOfVowels);
            this.Controls.Add(this.numberOfConsents);
            this.Controls.Add(this.numberOfSentences);
            this.Controls.Add(this.numberOfWordsInString);
            this.Controls.Add(this.substringReplacement);
            this.Controls.Add(this.inputTextBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TextCalculator";
            this.Text = "Текстовый калькулятор";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox inputTextBox;
        private System.Windows.Forms.Button substringReplacement;
        private System.Windows.Forms.Button numberOfWordsInString;
        private System.Windows.Forms.Button numberOfSentences;
        private System.Windows.Forms.Button numberOfConsents;
        private System.Windows.Forms.Button numberOfVowels;
        private System.Windows.Forms.Button lengthString;
        private System.Windows.Forms.Button getSymbolByIndex;
        private System.Windows.Forms.Button deletingSubstrings;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox outputTextBox;
        private System.Windows.Forms.Label errorLabel;
    }
}

