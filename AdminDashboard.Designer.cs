namespace MeetingRoom
{
    partial class AdminDashboard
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            btnLogout = new Button();
            btnManageBookings = new Button();
            btnManageRooms = new Button();
            btnHome = new Button();
            lblLogo = new Label();
            pnlMain = new Panel();
            grpRecent = new GroupBox();
            dgvRecent = new DataGridView();
            pnlCardPending = new Panel();
            lblPendingCount = new Label();
            lblPendingTitle = new Label();
            pnlCardBookings = new Panel();
            lblBookingsCount = new Label();
            lblBookingsTitle = new Label();
            pnlCardRooms = new Panel();
            lblRoomsCount = new Label();
            lblRoomsTitle = new Label();
            pnlHeader = new Panel();
            lblWelcome = new Label();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            grpRecent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecent).BeginInit();
            pnlCardPending.SuspendLayout();
            pnlCardBookings.SuspendLayout();
            pnlCardRooms.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(11, 37, 69);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnManageBookings);
            pnlSidebar.Controls.Add(btnManageRooms);
            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(3, 4, 3, 4);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(251, 800);
            pnlSidebar.TabIndex = 1;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(11, 37, 69);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 58, 100);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F);
            btnLogout.ForeColor = Color.FromArgb(143, 193, 227);
            btnLogout.Location = new Point(0, 707);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(29, 0, 0, 0);
            btnLogout.Size = new Size(251, 64);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnManageBookings
            // 
            btnManageBookings.BackColor = Color.FromArgb(11, 37, 69);
            btnManageBookings.Cursor = Cursors.Hand;
            btnManageBookings.FlatAppearance.BorderSize = 0;
            btnManageBookings.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 58, 100);
            btnManageBookings.FlatStyle = FlatStyle.Flat;
            btnManageBookings.Font = new Font("Segoe UI", 11F);
            btnManageBookings.ForeColor = Color.White;
            btnManageBookings.Location = new Point(0, 299);
            btnManageBookings.Margin = new Padding(3, 4, 3, 4);
            btnManageBookings.Name = "btnManageBookings";
            btnManageBookings.Padding = new Padding(29, 0, 0, 0);
            btnManageBookings.Size = new Size(251, 64);
            btnManageBookings.TabIndex = 3;
            btnManageBookings.Text = "Manage Bookings";
            btnManageBookings.TextAlign = ContentAlignment.MiddleLeft;
            btnManageBookings.UseVisualStyleBackColor = false;
            // 
            // btnManageRooms
            // 
            btnManageRooms.BackColor = Color.FromArgb(11, 37, 69);
            btnManageRooms.Cursor = Cursors.Hand;
            btnManageRooms.FlatAppearance.BorderSize = 0;
            btnManageRooms.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 58, 100);
            btnManageRooms.FlatStyle = FlatStyle.Flat;
            btnManageRooms.Font = new Font("Segoe UI", 11F);
            btnManageRooms.ForeColor = Color.White;
            btnManageRooms.Location = new Point(0, 229);
            btnManageRooms.Margin = new Padding(3, 4, 3, 4);
            btnManageRooms.Name = "btnManageRooms";
            btnManageRooms.Padding = new Padding(29, 0, 0, 0);
            btnManageRooms.Size = new Size(251, 64);
            btnManageRooms.TabIndex = 2;
            btnManageRooms.Text = "Manage Rooms";
            btnManageRooms.TextAlign = ContentAlignment.MiddleLeft;
            btnManageRooms.UseVisualStyleBackColor = false;
            btnManageRooms.Click += btnManageRooms_Click_1;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.FromArgb(24, 58, 100);
            btnHome.Cursor = Cursors.Hand;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 58, 100);
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Segoe UI", 11F);
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(0, 160);
            btnHome.Margin = new Padding(3, 4, 3, 4);
            btnHome.Name = "btnHome";
            btnHome.Padding = new Padding(29, 0, 0, 0);
            btnHome.Size = new Size(251, 64);
            btnHome.TabIndex = 1;
            btnHome.Text = "Dashboard";
            btnHome.TextAlign = ContentAlignment.MiddleLeft;
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 33);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(251, 93);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "Meeting Room\r\nAdmin Panel";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.White;
            pnlMain.Controls.Add(grpRecent);
            pnlMain.Controls.Add(pnlCardPending);
            pnlMain.Controls.Add(pnlCardBookings);
            pnlMain.Controls.Add(pnlCardRooms);
            pnlMain.Controls.Add(pnlHeader);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(251, 0);
            pnlMain.Margin = new Padding(3, 4, 3, 4);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(892, 800);
            pnlMain.TabIndex = 0;
            // 
            // grpRecent
            // 
            grpRecent.Controls.Add(dgvRecent);
            grpRecent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpRecent.ForeColor = Color.FromArgb(11, 37, 69);
            grpRecent.Location = new Point(29, 247);
            grpRecent.Margin = new Padding(3, 4, 3, 4);
            grpRecent.Name = "grpRecent";
            grpRecent.Padding = new Padding(3, 4, 3, 4);
            grpRecent.Size = new Size(834, 513);
            grpRecent.TabIndex = 4;
            grpRecent.TabStop = false;
            grpRecent.Text = "Recent Bookings";
            // 
            // dgvRecent
            // 
            dgvRecent.AllowUserToAddRows = false;
            dgvRecent.AllowUserToDeleteRows = false;
            dgvRecent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecent.BackgroundColor = Color.White;
            dgvRecent.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(11, 37, 69);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(11, 37, 69);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvRecent.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRecent.ColumnHeadersHeight = 36;
            dgvRecent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRecent.EnableHeadersVisualStyles = false;
            dgvRecent.GridColor = Color.FromArgb(224, 230, 238);
            dgvRecent.Location = new Point(11, 37);
            dgvRecent.Margin = new Padding(3, 4, 3, 4);
            dgvRecent.MultiSelect = false;
            dgvRecent.Name = "dgvRecent";
            dgvRecent.ReadOnly = true;
            dgvRecent.RowHeadersVisible = false;
            dgvRecent.RowHeadersWidth = 51;
            dgvRecent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecent.Size = new Size(811, 460);
            dgvRecent.TabIndex = 0;
            // 
            // pnlCardPending
            // 
            pnlCardPending.BackColor = Color.FromArgb(234, 243, 251);
            pnlCardPending.Controls.Add(lblPendingCount);
            pnlCardPending.Controls.Add(lblPendingTitle);
            pnlCardPending.Location = new Point(593, 113);
            pnlCardPending.Margin = new Padding(3, 4, 3, 4);
            pnlCardPending.Name = "pnlCardPending";
            pnlCardPending.Size = new Size(269, 107);
            pnlCardPending.TabIndex = 3;
            // 
            // lblPendingCount
            // 
            lblPendingCount.AutoSize = true;
            lblPendingCount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblPendingCount.ForeColor = Color.FromArgb(11, 37, 69);
            lblPendingCount.Location = new Point(15, 44);
            lblPendingCount.Name = "lblPendingCount";
            lblPendingCount.Size = new Size(40, 46);
            lblPendingCount.TabIndex = 1;
            lblPendingCount.Text = "0";
            // 
            // lblPendingTitle
            // 
            lblPendingTitle.AutoSize = true;
            lblPendingTitle.Font = new Font("Segoe UI", 10F);
            lblPendingTitle.ForeColor = Color.FromArgb(91, 107, 125);
            lblPendingTitle.Location = new Point(17, 13);
            lblPendingTitle.Name = "lblPendingTitle";
            lblPendingTitle.Size = new Size(145, 23);
            lblPendingTitle.TabIndex = 0;
            lblPendingTitle.Text = "Pending Requests";
            // 
            // pnlCardBookings
            // 
            pnlCardBookings.BackColor = Color.FromArgb(234, 243, 251);
            pnlCardBookings.Controls.Add(lblBookingsCount);
            pnlCardBookings.Controls.Add(lblBookingsTitle);
            pnlCardBookings.Location = new Point(311, 113);
            pnlCardBookings.Margin = new Padding(3, 4, 3, 4);
            pnlCardBookings.Name = "pnlCardBookings";
            pnlCardBookings.Size = new Size(269, 107);
            pnlCardBookings.TabIndex = 2;
            // 
            // lblBookingsCount
            // 
            lblBookingsCount.AutoSize = true;
            lblBookingsCount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBookingsCount.ForeColor = Color.FromArgb(11, 37, 69);
            lblBookingsCount.Location = new Point(15, 44);
            lblBookingsCount.Name = "lblBookingsCount";
            lblBookingsCount.Size = new Size(40, 46);
            lblBookingsCount.TabIndex = 1;
            lblBookingsCount.Text = "0";
            // 
            // lblBookingsTitle
            // 
            lblBookingsTitle.AutoSize = true;
            lblBookingsTitle.Font = new Font("Segoe UI", 10F);
            lblBookingsTitle.ForeColor = Color.FromArgb(91, 107, 125);
            lblBookingsTitle.Location = new Point(17, 13);
            lblBookingsTitle.Name = "lblBookingsTitle";
            lblBookingsTitle.Size = new Size(120, 23);
            lblBookingsTitle.TabIndex = 0;
            lblBookingsTitle.Text = "Total Bookings";
            // 
            // pnlCardRooms
            // 
            pnlCardRooms.BackColor = Color.FromArgb(234, 243, 251);
            pnlCardRooms.Controls.Add(lblRoomsCount);
            pnlCardRooms.Controls.Add(lblRoomsTitle);
            pnlCardRooms.Location = new Point(29, 113);
            pnlCardRooms.Margin = new Padding(3, 4, 3, 4);
            pnlCardRooms.Name = "pnlCardRooms";
            pnlCardRooms.Size = new Size(269, 107);
            pnlCardRooms.TabIndex = 1;
            // 
            // lblRoomsCount
            // 
            lblRoomsCount.AutoSize = true;
            lblRoomsCount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblRoomsCount.ForeColor = Color.FromArgb(11, 37, 69);
            lblRoomsCount.Location = new Point(15, 44);
            lblRoomsCount.Name = "lblRoomsCount";
            lblRoomsCount.Size = new Size(40, 46);
            lblRoomsCount.TabIndex = 1;
            lblRoomsCount.Text = "0";
            // 
            // lblRoomsTitle
            // 
            lblRoomsTitle.AutoSize = true;
            lblRoomsTitle.Font = new Font("Segoe UI", 10F);
            lblRoomsTitle.ForeColor = Color.FromArgb(91, 107, 125);
            lblRoomsTitle.Location = new Point(17, 13);
            lblRoomsTitle.Name = "lblRoomsTitle";
            lblRoomsTitle.Size = new Size(103, 23);
            lblRoomsTitle.TabIndex = 0;
            lblRoomsTitle.Text = "Total Rooms";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(234, 243, 251);
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(892, 87);
            pnlHeader.TabIndex = 0;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(11, 37, 69);
            lblWelcome.Location = new Point(29, 21);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(235, 37);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome, Admin";
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1143, 800);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "AdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Meeting Room Booking System - Admin Dashboard";
            pnlSidebar.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            grpRecent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecent).EndInit();
            pnlCardPending.ResumeLayout(false);
            pnlCardPending.PerformLayout();
            pnlCardBookings.ResumeLayout(false);
            pnlCardBookings.PerformLayout();
            pnlCardRooms.ResumeLayout(false);
            pnlCardRooms.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnManageBookings;
        private System.Windows.Forms.Button btnManageRooms;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.GroupBox grpRecent;
        private System.Windows.Forms.DataGridView dgvRecent;
        private System.Windows.Forms.Panel pnlCardPending;
        private System.Windows.Forms.Label lblPendingCount;
        private System.Windows.Forms.Label lblPendingTitle;
        private System.Windows.Forms.Panel pnlCardBookings;
        private System.Windows.Forms.Label lblBookingsCount;
        private System.Windows.Forms.Label lblBookingsTitle;
        private System.Windows.Forms.Panel pnlCardRooms;
        private System.Windows.Forms.Label lblRoomsCount;
        private System.Windows.Forms.Label lblRoomsTitle;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblWelcome;
    }
}