namespace MeetingRoom
{
    partial class UserDashboard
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
            btnMyBookings = new Button();
            btnBookRoom = new Button();
            btnHome = new Button();
            lblLogo = new Label();
            pnlMain = new Panel();
            grpProfile = new GroupBox();
            lblProfileRole = new Label();
            lblProfileEmail = new Label();
            lblProfileName = new Label();
            grpRooms = new GroupBox();
            dgvRooms = new DataGridView();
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
            grpProfile.SuspendLayout();
            grpRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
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
            pnlSidebar.Controls.Add(btnMyBookings);
            pnlSidebar.Controls.Add(btnBookRoom);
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
            btnLogout.Click += btnLogout_Click;
            // 
            // btnMyBookings
            // 
            btnMyBookings.BackColor = Color.FromArgb(11, 37, 69);
            btnMyBookings.Cursor = Cursors.Hand;
            btnMyBookings.FlatAppearance.BorderSize = 0;
            btnMyBookings.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 58, 100);
            btnMyBookings.FlatStyle = FlatStyle.Flat;
            btnMyBookings.Font = new Font("Segoe UI", 11F);
            btnMyBookings.ForeColor = Color.White;
            btnMyBookings.Location = new Point(0, 299);
            btnMyBookings.Margin = new Padding(3, 4, 3, 4);
            btnMyBookings.Name = "btnMyBookings";
            btnMyBookings.Padding = new Padding(29, 0, 0, 0);
            btnMyBookings.Size = new Size(251, 64);
            btnMyBookings.TabIndex = 3;
            btnMyBookings.Text = "My Bookings";
            btnMyBookings.TextAlign = ContentAlignment.MiddleLeft;
            btnMyBookings.UseVisualStyleBackColor = false;
            btnMyBookings.Click += btnMyBookings_Click;
            // 
            // btnBookRoom
            // 
            btnBookRoom.BackColor = Color.FromArgb(11, 37, 69);
            btnBookRoom.Cursor = Cursors.Hand;
            btnBookRoom.FlatAppearance.BorderSize = 0;
            btnBookRoom.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 58, 100);
            btnBookRoom.FlatStyle = FlatStyle.Flat;
            btnBookRoom.Font = new Font("Segoe UI", 11F);
            btnBookRoom.ForeColor = Color.White;
            btnBookRoom.Location = new Point(0, 229);
            btnBookRoom.Margin = new Padding(3, 4, 3, 4);
            btnBookRoom.Name = "btnBookRoom";
            btnBookRoom.Padding = new Padding(29, 0, 0, 0);
            btnBookRoom.Size = new Size(251, 64);
            btnBookRoom.TabIndex = 2;
            btnBookRoom.Text = "Book Room";
            btnBookRoom.TextAlign = ContentAlignment.MiddleLeft;
            btnBookRoom.UseVisualStyleBackColor = false;
            btnBookRoom.Click += btnBookRoom_Click;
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
            lblLogo.Text = "Meeting Room\r\nBooking";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.White;
            pnlMain.Controls.Add(grpProfile);
            pnlMain.Controls.Add(grpRooms);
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
            // grpProfile
            // 
            grpProfile.Controls.Add(lblProfileRole);
            grpProfile.Controls.Add(lblProfileEmail);
            grpProfile.Controls.Add(lblProfileName);
            grpProfile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpProfile.ForeColor = Color.FromArgb(11, 37, 69);
            grpProfile.Location = new Point(594, 247);
            grpProfile.Margin = new Padding(3, 4, 3, 4);
            grpProfile.Name = "grpProfile";
            grpProfile.Padding = new Padding(3, 4, 3, 4);
            grpProfile.Size = new Size(269, 513);
            grpProfile.TabIndex = 5;
            grpProfile.TabStop = false;
            grpProfile.Text = "My Profile";
            // 
            // lblProfileRole
            // 
            lblProfileRole.Font = new Font("Segoe UI", 10F);
            lblProfileRole.ForeColor = Color.FromArgb(60, 75, 95);
            lblProfileRole.Location = new Point(17, 200);
            lblProfileRole.Name = "lblProfileRole";
            lblProfileRole.Size = new Size(234, 40);
            lblProfileRole.TabIndex = 2;
            lblProfileRole.Text = "Role: User";
            // 
            // lblProfileEmail
            // 
            lblProfileEmail.Font = new Font("Segoe UI", 10F);
            lblProfileEmail.ForeColor = Color.FromArgb(60, 75, 95);
            lblProfileEmail.Location = new Point(17, 127);
            lblProfileEmail.Name = "lblProfileEmail";
            lblProfileEmail.Size = new Size(234, 60);
            lblProfileEmail.TabIndex = 1;
            lblProfileEmail.Text = "Email: -";
            // 
            // lblProfileName
            // 
            lblProfileName.Font = new Font("Segoe UI", 10F);
            lblProfileName.ForeColor = Color.FromArgb(60, 75, 95);
            lblProfileName.Location = new Point(17, 53);
            lblProfileName.Name = "lblProfileName";
            lblProfileName.Size = new Size(234, 60);
            lblProfileName.TabIndex = 0;
            lblProfileName.Text = "Name: -";
            // 
            // grpRooms
            // 
            grpRooms.Controls.Add(dgvRooms);
            grpRooms.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpRooms.ForeColor = Color.FromArgb(11, 37, 69);
            grpRooms.Location = new Point(29, 247);
            grpRooms.Margin = new Padding(3, 4, 3, 4);
            grpRooms.Name = "grpRooms";
            grpRooms.Padding = new Padding(3, 4, 3, 4);
            grpRooms.Size = new Size(549, 513);
            grpRooms.TabIndex = 4;
            grpRooms.TabStop = false;
            grpRooms.Text = "Available Rooms";
            // 
            // dgvRooms
            // 
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AllowUserToDeleteRows = false;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.BackgroundColor = Color.White;
            dgvRooms.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(11, 37, 69);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(11, 37, 69);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvRooms.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRooms.ColumnHeadersHeight = 36;
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRooms.EnableHeadersVisualStyles = false;
            dgvRooms.GridColor = Color.FromArgb(224, 230, 238);
            dgvRooms.Location = new Point(11, 37);
            dgvRooms.Margin = new Padding(3, 4, 3, 4);
            dgvRooms.MultiSelect = false;
            dgvRooms.Name = "dgvRooms";
            dgvRooms.ReadOnly = true;
            dgvRooms.RowHeadersVisible = false;
            dgvRooms.RowHeadersWidth = 51;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.Size = new Size(526, 460);
            dgvRooms.TabIndex = 0;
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
            lblBookingsTitle.Size = new Size(107, 23);
            lblBookingsTitle.TabIndex = 0;
            lblBookingsTitle.Text = "My Bookings";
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
            lblRoomsTitle.Size = new Size(135, 23);
            lblRoomsTitle.TabIndex = 0;
            lblRoomsTitle.Text = "Available Rooms";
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
            lblWelcome.Size = new Size(208, 37);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome, User";
            // 
            // UserDashboard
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
            Name = "UserDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Meeting Room Booking System - User Dashboard";
            Load += UserDashboard_Load;
            pnlSidebar.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            grpProfile.ResumeLayout(false);
            grpRooms.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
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
        private System.Windows.Forms.Button btnMyBookings;
        private System.Windows.Forms.Button btnBookRoom;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.GroupBox grpProfile;
        private System.Windows.Forms.Label lblProfileRole;
        private System.Windows.Forms.Label lblProfileEmail;
        private System.Windows.Forms.Label lblProfileName;
        private System.Windows.Forms.GroupBox grpRooms;
        private System.Windows.Forms.DataGridView dgvRooms;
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