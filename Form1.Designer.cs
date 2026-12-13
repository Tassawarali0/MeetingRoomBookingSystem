namespace MeetingRoom
{
    partial class LoginForm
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
            linkRegister = new LinkLabel();
            lblNoAccount = new Label();
            btnLogin = new Button();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblSubtitle = new Label();
            lblWelcome = new Label();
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
            lblTagline.Text = "Book rooms. Save time.";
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
            pnlRight.Controls.Add(linkRegister);
            pnlRight.Controls.Add(lblNoAccount);
            pnlRight.Controls.Add(btnLogin);
            pnlRight.Controls.Add(txtPassword);
            pnlRight.Controls.Add(lblPassword);
            pnlRight.Controls.Add(txtEmail);
            pnlRight.Controls.Add(lblEmail);
            pnlRight.Controls.Add(lblSubtitle);
            pnlRight.Controls.Add(lblWelcome);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(389, 0);
            pnlRight.Margin = new Padding(3, 4, 3, 4);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(640, 733);
            pnlRight.TabIndex = 0;
            // 
            // linkRegister
            // 
            linkRegister.AutoSize = true;
            linkRegister.Font = new Font("Segoe UI", 10F);
            linkRegister.LinkColor = Color.FromArgb(31, 111, 178);
            linkRegister.Location = new Point(314, 547);
            linkRegister.Name = "linkRegister";
            linkRegister.Size = new Size(110, 23);
            linkRegister.TabIndex = 8;
            linkRegister.TabStop = true;
            linkRegister.Text = "Register here";
            linkRegister.LinkClicked += linkRegister_LinkClicked;
            // 
            // lblNoAccount
            // 
            lblNoAccount.AutoSize = true;
            lblNoAccount.Font = new Font("Segoe UI", 10F);
            lblNoAccount.ForeColor = Color.FromArgb(91, 107, 125);
            lblNoAccount.Location = new Point(137, 547);
            lblNoAccount.Name = "lblNoAccount";
            lblNoAccount.Size = new Size(191, 23);
            lblNoAccount.TabIndex = 7;
            lblNoAccount.Text = "Don't have an account?";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(11, 37, 69);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(91, 453);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(457, 60);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(91, 367);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(457, 32);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.ForeColor = Color.FromArgb(11, 37, 69);
            lblPassword.Location = new Point(95, 333);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(80, 23);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(91, 267);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(457, 32);
            txtEmail.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F);
            lblEmail.ForeColor = Color.FromArgb(11, 37, 69);
            lblEmail.Location = new Point(95, 233);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(51, 23);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(91, 107, 125);
            lblSubtitle.Location = new Point(95, 157);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(178, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Login to your account";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(11, 37, 69);
            lblWelcome.Location = new Point(91, 93);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(277, 50);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome Back";
            // 
            // LoginForm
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
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Meeting Room Booking System - Login";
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
        private System.Windows.Forms.LinkLabel linkRegister;
        private System.Windows.Forms.Label lblNoAccount;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblWelcome;
    }
}