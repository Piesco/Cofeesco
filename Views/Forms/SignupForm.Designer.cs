namespace Madd.Views.Forms
{
    partial class SignupForm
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
            label1 = new Label();
            textName = new TextBox();
            textPhone = new TextBox();
            label2 = new Label();
            textUsername = new TextBox();
            label3 = new Label();
            textEmail = new TextBox();
            label4 = new Label();
            textConfirmPassword = new TextBox();
            label5 = new Label();
            textPassword = new TextBox();
            label6 = new Label();
            textAddress = new TextBox();
            label7 = new Label();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 48);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // textName
            // 
            textName.Location = new Point(43, 71);
            textName.Name = "textName";
            textName.Size = new Size(199, 27);
            textName.TabIndex = 1;
            textName.TextChanged += textBox1_TextChanged;
            // 
            // textPhone
            // 
            textPhone.Location = new Point(248, 71);
            textPhone.Name = "textPhone";
            textPhone.Size = new Size(199, 27);
            textPhone.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(248, 48);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 2;
            label2.Text = "Phone";
            // 
            // textUsername
            // 
            textUsername.Location = new Point(248, 145);
            textUsername.Name = "textUsername";
            textUsername.Size = new Size(199, 27);
            textUsername.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(249, 122);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 6;
            label3.Text = "Username";
            // 
            // textEmail
            // 
            textEmail.Location = new Point(43, 145);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(199, 27);
            textEmail.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 122);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 4;
            label4.Text = "Email";
            // 
            // textConfirmPassword
            // 
            textConfirmPassword.Location = new Point(248, 208);
            textConfirmPassword.Name = "textConfirmPassword";
            textConfirmPassword.Size = new Size(199, 27);
            textConfirmPassword.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(248, 185);
            label5.Name = "label5";
            label5.Size = new Size(127, 20);
            label5.TabIndex = 10;
            label5.Text = "Confirm Password";
            // 
            // textPassword
            // 
            textPassword.Location = new Point(43, 208);
            textPassword.Name = "textPassword";
            textPassword.Size = new Size(199, 27);
            textPassword.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(43, 185);
            label6.Name = "label6";
            label6.Size = new Size(70, 20);
            label6.TabIndex = 8;
            label6.Text = "Password";
            // 
            // textAddress
            // 
            textAddress.Location = new Point(43, 270);
            textAddress.Multiline = true;
            textAddress.Name = "textAddress";
            textAddress.Size = new Size(404, 141);
            textAddress.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(43, 247);
            label7.Name = "label7";
            label7.Size = new Size(62, 20);
            label7.TabIndex = 12;
            label7.Text = "Address";
            // 
            // button1
            // 
            button1.Location = new Point(43, 434);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 14;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(165, 434);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 15;
            button2.Text = "Submit";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // SignupForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(494, 600);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textAddress);
            Controls.Add(label7);
            Controls.Add(textConfirmPassword);
            Controls.Add(label5);
            Controls.Add(textPassword);
            Controls.Add(label6);
            Controls.Add(textUsername);
            Controls.Add(label3);
            Controls.Add(textEmail);
            Controls.Add(label4);
            Controls.Add(textPhone);
            Controls.Add(label2);
            Controls.Add(textName);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SignupForm";
            Text = "SignupForm";
            Load += SignupForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textName;
        private TextBox textPhone;
        private Label label2;
        private TextBox textUsername;
        private Label label3;
        private TextBox textEmail;
        private Label label4;
        private TextBox textConfirmPassword;
        private Label label5;
        private TextBox textPassword;
        private Label label6;
        private TextBox textAddress;
        private Label label7;
        private Button button1;
        private Button button2;
    }
}