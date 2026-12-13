namespace MeetingRoom
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlLeft = new Panel();
            lblTagline = new Label();
            lblAppTitle = new Label();
            pnlRight = new Panel();
            linkLogin = new LinkLabel();
            lblHaveAccount = new Label();
            btnRegister = new Button();
            txtConfirmPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            lblSubtitle = new Label();
            lblCreate = new Label();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(11, 37, 69);
            pnlLeft.Controls.Add(lblTagline);
            pnlLeft.Controls.Add(lblAppTitle);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(3, 4, 3, 4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(389, 733);
            pnlLeft.TabIndex = 1;
            // 
            // lblTagline
            // 
            lblTagline.Font = new Font("Segoe UI", 11F);
            lblTagline.ForeColor = Color.FromArgb(143, 193, 227);
            lblTagline.Location = new Point(0, 393);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(389, 40);
            lblTagline.TabIndex = 1;
            lblTagline.Text = "Create your account";
            lblTagline.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAppTitle
            // 
            lblAppTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(0, 253);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(389, 133);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "Meeting Room\r\nBooking System";
            lblAppTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(linkLogin);
            pnlRight.Controls.Add(lblHaveAccount);
            pnlRight.Controls.Add(btnRegister);
            pnlRight.Controls.Add(txtConfirmPassword);
            pnlRight.Controls.Add(lblConfirmPassword);
            pnlRight.Controls.Add(txtPassword);
            pnlRight.Controls.Add(lblPassword);
            pnlRight.Controls.Add(txtEmail);
            pnlRight.Controls.Add(lblEmail);
            pnlRight.Controls.Add(txtFullName);
            pnlRight.Controls.Add(lblFullName);
            pnlRight.Controls.Add(lblSubtitle);
            pnlRight.Controls.Add(lblCreate);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(389, 0);
            pnlRight.Margin = new Padding(3, 4, 3, 4);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(640, 733);
            pnlRight.TabIndex = 0;
            // 
            // linkLogin
            // 
            linkLogin.AutoSize = true;
            linkLogin.Font = new Font("Segoe UI", 10F);
            linkLogin.LinkColor = Color.FromArgb(31, 111, 178);
            linkLogin.Location = new Point(322, 624);
            linkLogin.Name = "linkLogin";
            linkLogin.Size = new Size(91, 23);
            linkLogin.TabIndex = 12;
            linkLogin.TabStop = true;
            linkLogin.Text = "Login here";
            linkLogin.LinkClicked += linkLogin_LinkClicked;
            // 
            // lblHaveAccount
            // 
            lblHaveAccount.AutoSize = true;
            lblHaveAccount.Font = new Font("Segoe UI", 10F);
            lblHaveAccount.ForeColor = Color.FromArgb(91, 107, 125);
            lblHaveAccount.Location = new Point(131, 624);
            lblHaveAccount.Name = "lblHaveAccount";
            lblHaveAccount.Size = new Size(206, 23);
            lblHaveAccount.TabIndex = 11;
            lblHaveAccount.Text = "Already have an account?";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(11, 37, 69);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(91, 540);
            btnRegister.Margin = new Padding(3, 4, 3, 4);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(457, 60);
            btnRegister.TabIndex = 10;
            btnRegister.Text = "REGISTER";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Segoe UI", 11F);
            txtConfirmPassword.Location = new Point(91, 457);
            txtConfirmPassword.Margin = new Padding(3, 4, 3, 4);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(457, 32);
            txtConfirmPassword.TabIndex = 9;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 10F);
            lblConfirmPassword.ForeColor = Color.FromArgb(11, 37, 69);
            lblConfirmPassword.Location = new Point(95, 427);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(146, 23);
            lblConfirmPassword.TabIndex = 8;
            lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(91, 371);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(457, 32);
            txtPassword.TabIndex = 7;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.ForeColor = Color.FromArgb(11, 37, 69);
            lblPassword.Location = new Point(95, 340);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(80, 23);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Password";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(91, 284);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(457, 32);
            txtEmail.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F);
            lblEmail.ForeColor = Color.FromArgb(11, 37, 69);
            lblEmail.Location = new Point(95, 253);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(51, 23);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email";
            // 
            // txtFullName
            // 
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI", 11F);
            txtFullName.Location = new Point(91, 197);
            txtFullName.Margin = new Padding(3, 4, 3, 4);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(457, 32);
            txtFullName.TabIndex = 3;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 10F);
            lblFullName.ForeColor = Color.FromArgb(11, 37, 69);
            lblFullName.Location = new Point(95, 167);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(87, 23);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(91, 107, 125);
            lblSubtitle.Location = new Point(95, 111);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(179, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Register as a new user";
            // 
            // lblCreate
            // 
            lblCreate.AutoSize = true;
            lblCreate.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblCreate.ForeColor = Color.FromArgb(11, 37, 69);
            lblCreate.Location = new Point(91, 47);
            lblCreate.Name = "lblCreate";
            lblCreate.Size = new Size(287, 50);
            lblCreate.TabIndex = 0;
            lblCreate.Text = "Create Account";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1029, 733);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Meeting Room Booking System - Register";
            pnlLeft.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.LinkLabel linkLogin;
        private System.Windows.Forms.Label lblHaveAccount;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblCreate;
    }
}