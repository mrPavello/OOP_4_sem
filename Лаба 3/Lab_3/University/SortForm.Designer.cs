namespace University
{
    partial class SortForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonOk = new System.Windows.Forms.Button();
            this.checkBoxGroup = new System.Windows.Forms.CheckBox();
            this.checkBoxSpecialization = new System.Windows.Forms.CheckBox();
            this.checkBoxFaculty = new System.Windows.Forms.CheckBox();
            this.checkBoxCourse = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // textBoxResult
            // 
            this.textBoxResult.Location = new System.Drawing.Point(13, 13);
            this.textBoxResult.Multiline = true;
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult.Size = new System.Drawing.Size(268, 276);
            this.textBoxResult.TabIndex = 0;
            // 
            // buttonCancel
            // 
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(13, 295);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonCancel.TabIndex = 21;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonOk
            // 
            this.buttonOk.Location = new System.Drawing.Point(341, 295);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new System.Drawing.Size(75, 23);
            this.buttonOk.TabIndex = 20;
            this.buttonOk.Text = "Ок";
            this.buttonOk.UseVisualStyleBackColor = true;
            this.buttonOk.Click += new System.EventHandler(this.buttonOk_Click);
            // 
            // checkBoxGroup
            // 
            this.checkBoxGroup.AutoSize = true;
            this.checkBoxGroup.Location = new System.Drawing.Point(288, 13);
            this.checkBoxGroup.Name = "checkBoxGroup";
            this.checkBoxGroup.Size = new System.Drawing.Size(94, 20);
            this.checkBoxGroup.TabIndex = 22;
            this.checkBoxGroup.Text = "по группе";
            this.checkBoxGroup.UseVisualStyleBackColor = true;
            // 
            // checkBoxSpecialization
            // 
            this.checkBoxSpecialization.AutoSize = true;
            this.checkBoxSpecialization.Location = new System.Drawing.Point(288, 40);
            this.checkBoxSpecialization.Name = "checkBoxSpecialization";
            this.checkBoxSpecialization.Size = new System.Drawing.Size(148, 20);
            this.checkBoxSpecialization.TabIndex = 23;
            this.checkBoxSpecialization.Text = "по специальности";
            this.checkBoxSpecialization.UseVisualStyleBackColor = true;
            // 
            // checkBoxFaculty
            // 
            this.checkBoxFaculty.AutoSize = true;
            this.checkBoxFaculty.Location = new System.Drawing.Point(288, 67);
            this.checkBoxFaculty.Name = "checkBoxFaculty";
            this.checkBoxFaculty.Size = new System.Drawing.Size(127, 20);
            this.checkBoxFaculty.TabIndex = 24;
            this.checkBoxFaculty.Text = "по факультету";
            this.checkBoxFaculty.UseVisualStyleBackColor = true;
            // 
            // checkBoxCourse
            // 
            this.checkBoxCourse.AutoSize = true;
            this.checkBoxCourse.Location = new System.Drawing.Point(288, 94);
            this.checkBoxCourse.Name = "checkBoxCourse";
            this.checkBoxCourse.Size = new System.Drawing.Size(86, 20);
            this.checkBoxCourse.TabIndex = 25;
            this.checkBoxCourse.Text = "по курсу";
            this.checkBoxCourse.UseVisualStyleBackColor = true;
            // 
            // SortForm
            // 
            this.AcceptButton = this.buttonOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(446, 327);
            this.Controls.Add(this.checkBoxCourse);
            this.Controls.Add(this.checkBoxFaculty);
            this.Controls.Add(this.checkBoxSpecialization);
            this.Controls.Add(this.checkBoxGroup);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOk);
            this.Controls.Add(this.textBoxResult);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SortForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Сортировка";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonOk;
        private System.Windows.Forms.CheckBox checkBoxGroup;
        private System.Windows.Forms.CheckBox checkBoxSpecialization;
        private System.Windows.Forms.CheckBox checkBoxFaculty;
        private System.Windows.Forms.CheckBox checkBoxCourse;
    }
}