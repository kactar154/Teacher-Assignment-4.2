namespace Teacher_Assignment_4._2
{
    partial class loginPage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            userNameTxt = new TextBox();
            passwordTxt = new TextBox();
            label1 = new Label();
            label2 = new Label();
            attemptLogin = new Button();
            SuspendLayout();
            // 
            // userNameTxt
            // 
            userNameTxt.Location = new Point(323, 182);
            userNameTxt.Name = "userNameTxt";
            userNameTxt.Size = new Size(100, 23);
            userNameTxt.TabIndex = 0;
            // 
            // passwordTxt
            // 
            passwordTxt.Location = new Point(323, 225);
            passwordTxt.Name = "passwordTxt";
            passwordTxt.Size = new Size(100, 23);
            passwordTxt.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(255, 185);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 2;
            label1.Text = "UserName";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(255, 228);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 3;
            label2.Text = "Password";
            // 
            // attemptLogin
            // 
            attemptLogin.Location = new Point(441, 225);
            attemptLogin.Name = "attemptLogin";
            attemptLogin.Size = new Size(75, 23);
            attemptLogin.TabIndex = 4;
            attemptLogin.Text = "Login";
            attemptLogin.UseVisualStyleBackColor = true;
            attemptLogin.Click += attemptLogin_Click;
            // 
            // loginPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(attemptLogin);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(passwordTxt);
            Controls.Add(userNameTxt);
            Name = "loginPage";
            Text = "LoginPage";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox userNameTxt;
        private TextBox passwordTxt;
        private Label label1;
        private Label label2;
        private Button attemptLogin;
    }
}
