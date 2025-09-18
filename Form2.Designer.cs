namespace Teacher_Assignment_4._2
{
    partial class Form2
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
            dataGridView1 = new DataGridView();
            checkedListBox1 = new CheckedListBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            addStudentBtn = new Button();
            deleteStudentBtn = new Button();
            studentIdTxt = new TextBox();
            studentNameTxt = new TextBox();
            gpaTxt = new TextBox();
            gradeTxt = new TextBox();
            label4 = new Label();
            checkBox1 = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(224, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(564, 248);
            dataGridView1.TabIndex = 0;
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(12, 12);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(135, 148);
            checkedListBox1.TabIndex = 1;
            checkedListBox1.SelectedIndexChanged += checkedListBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 348);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 2;
            label1.Text = "StudentID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(127, 348);
            label2.Name = "label2";
            label2.Size = new Size(80, 15);
            label2.TabIndex = 3;
            label2.Text = "StudentName";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(260, 348);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 4;
            label3.Text = "Gpa";
            // 
            // addStudentBtn
            // 
            addStudentBtn.Location = new Point(624, 415);
            addStudentBtn.Name = "addStudentBtn";
            addStudentBtn.Size = new Size(75, 23);
            addStudentBtn.TabIndex = 5;
            addStudentBtn.Text = "Add";
            addStudentBtn.UseVisualStyleBackColor = true;
            addStudentBtn.Click += addStudentBtn_Click;
            // 
            // deleteStudentBtn
            // 
            deleteStudentBtn.Location = new Point(713, 415);
            deleteStudentBtn.Name = "deleteStudentBtn";
            deleteStudentBtn.Size = new Size(75, 23);
            deleteStudentBtn.TabIndex = 6;
            deleteStudentBtn.Text = "Delete";
            deleteStudentBtn.UseVisualStyleBackColor = true;
            deleteStudentBtn.Click += deleteStudentBtn_Click;
            // 
            // studentIdTxt
            // 
            studentIdTxt.Location = new Point(12, 366);
            studentIdTxt.Name = "studentIdTxt";
            studentIdTxt.Size = new Size(100, 23);
            studentIdTxt.TabIndex = 7;
            // 
            // studentNameTxt
            // 
            studentNameTxt.Location = new Point(118, 366);
            studentNameTxt.Name = "studentNameTxt";
            studentNameTxt.Size = new Size(100, 23);
            studentNameTxt.TabIndex = 8;
            // 
            // gpaTxt
            // 
            gpaTxt.Location = new Point(224, 366);
            gpaTxt.Name = "gpaTxt";
            gpaTxt.Size = new Size(100, 23);
            gpaTxt.TabIndex = 9;
            // 
            // gradeTxt
            // 
            gradeTxt.Location = new Point(330, 366);
            gradeTxt.Name = "gradeTxt";
            gradeTxt.Size = new Size(100, 23);
            gradeTxt.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(361, 348);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 11;
            label4.Text = "Grade";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(12, 166);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(82, 19);
            checkBox1.TabIndex = 12;
            checkBox1.Text = "checkBox1";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(checkBox1);
            Controls.Add(label4);
            Controls.Add(gradeTxt);
            Controls.Add(gpaTxt);
            Controls.Add(studentNameTxt);
            Controls.Add(studentIdTxt);
            Controls.Add(deleteStudentBtn);
            Controls.Add(addStudentBtn);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(checkedListBox1);
            Controls.Add(dataGridView1);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private CheckedListBox checkedListBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button addStudentBtn;
        private Button deleteStudentBtn;
        private TextBox studentIdTxt;
        private TextBox studentNameTxt;
        private TextBox gpaTxt;
        private TextBox gradeTxt;
        private Label label4;
        private CheckBox checkBox1;
    }
}