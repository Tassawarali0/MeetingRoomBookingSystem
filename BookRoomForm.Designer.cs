namespace MeetingRoom
{
    partial class BookRoomForm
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            btnBack = new Button();
            lblTitle = new Label();
            grpBooking = new GroupBox();
            btnBook = new Button();
            txtPurpose = new TextBox();
            lblPurpose = new Label();
            dtpEndTime = new DateTimePicker();
            lblEndTime = new Label();
            dtpStartTime = new DateTimePicker();
            lblStartTime = new Label();
            dtpDate = new DateTimePicker();
            lblDate = new Label();
            cmbRoom = new ComboBox();
            lblRoom = new Label();
            grpRooms = new GroupBox();
            dgvRooms = new DataGridView();
            pnlHeader.SuspendLayout();
            grpBooking.SuspendLayout();
            grpRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(11, 37, 69);
            pnlHeader.Controls.Add(btnBack);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1029, 87);
            pnlHeader.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(143, 193, 227);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(11, 37, 69);
            btnBack.Location = new Point(869, 20);
            btnBack.Margin = new Padding(3, 4, 3, 4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(131, 48);
            btnBack.TabIndex = 1;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(29, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(303, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Book a Meeting Room";
            // 
            // grpBooking
            // 
            grpBooking.Controls.Add(btnBook);
            grpBooking.Controls.Add(txtPurpose);
            grpBooking.Controls.Add(lblPurpose);
            grpBooking.Controls.Add(dtpEndTime);
            grpBooking.Controls.Add(lblEndTime);
            grpBooking.Controls.Add(dtpStartTime);
            grpBooking.Controls.Add(lblStartTime);
            grpBooking.Controls.Add(dtpDate);
            grpBooking.Controls.Add(lblDate);
            grpBooking.Controls.Add(cmbRoom);
            grpBooking.Controls.Add(lblRoom);
            grpBooking.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpBooking.ForeColor = Color.FromArgb(11, 37, 69);
            grpBooking.Location = new Point(29, 113);
            grpBooking.Margin = new Padding(3, 4, 3, 4);
            grpBooking.Name = "grpBooking";
            grpBooking.Padding = new Padding(3, 4, 3, 4);
            grpBooking.Size = new Size(434, 553);
            grpBooking.TabIndex = 1;
            grpBooking.TabStop = false;
            grpBooking.Text = "Booking Details";
            // 
            // btnBook
            // 
            btnBook.BackColor = Color.FromArgb(11, 37, 69);
            btnBook.Cursor = Cursors.Hand;
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.FlatStyle = FlatStyle.Flat;
            btnBook.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnBook.ForeColor = Color.White;
            btnBook.Location = new Point(23, 467);
            btnBook.Margin = new Padding(3, 4, 3, 4);
            btnBook.Name = "btnBook";
            btnBook.Size = new Size(389, 60);
            btnBook.TabIndex = 10;
            btnBook.Text = "BOOK ROOM";
            btnBook.UseVisualStyleBackColor = false;
            btnBook.Click += btnBook_Click;
            // 
            // txtPurpose
            // 
            txtPurpose.BorderStyle = BorderStyle.FixedSingle;
            txtPurpose.Font = new Font("Segoe UI", 11F);
            txtPurpose.Location = new Point(23, 337);
            txtPurpose.Margin = new Padding(3, 4, 3, 4);
            txtPurpose.Multiline = true;
            txtPurpose.Name = "txtPurpose";
            txtPurpose.Size = new Size(388, 106);
            txtPurpose.TabIndex = 9;
            // 
            // lblPurpose
            // 
            lblPurpose.AutoSize = true;
            lblPurpose.Font = new Font("Segoe UI", 10F);
            lblPurpose.Location = new Point(26, 307);
            lblPurpose.Name = "lblPurpose";
            lblPurpose.Size = new Size(72, 23);
            lblPurpose.TabIndex = 8;
            lblPurpose.Text = "Purpose";
            // 
            // dtpEndTime
            // 
            dtpEndTime.Font = new Font("Segoe UI", 11F);
            dtpEndTime.Format = DateTimePickerFormat.Time;
            dtpEndTime.Location = new Point(229, 251);
            dtpEndTime.Margin = new Padding(3, 4, 3, 4);
            dtpEndTime.Name = "dtpEndTime";
            dtpEndTime.ShowUpDown = true;
            dtpEndTime.Size = new Size(182, 32);
            dtpEndTime.TabIndex = 7;
            // 
            // lblEndTime
            // 
            lblEndTime.AutoSize = true;
            lblEndTime.Font = new Font("Segoe UI", 10F);
            lblEndTime.Location = new Point(232, 220);
            lblEndTime.Name = "lblEndTime";
            lblEndTime.Size = new Size(81, 23);
            lblEndTime.TabIndex = 6;
            lblEndTime.Text = "End Time";
            // 
            // dtpStartTime
            // 
            dtpStartTime.Font = new Font("Segoe UI", 11F);
            dtpStartTime.Format = DateTimePickerFormat.Time;
            dtpStartTime.Location = new Point(23, 251);
            dtpStartTime.Margin = new Padding(3, 4, 3, 4);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.ShowUpDown = true;
            dtpStartTime.Size = new Size(182, 32);
            dtpStartTime.TabIndex = 5;
            // 
            // lblStartTime
            // 
            lblStartTime.AutoSize = true;
            lblStartTime.Font = new Font("Segoe UI", 10F);
            lblStartTime.Location = new Point(26, 220);
            lblStartTime.Name = "lblStartTime";
            lblStartTime.Size = new Size(87, 23);
            lblStartTime.TabIndex = 4;
            lblStartTime.Text = "Start Time";
            // 
            // dtpDate
            // 
            dtpDate.Font = new Font("Segoe UI", 11F);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(23, 164);
            dtpDate.Margin = new Padding(3, 4, 3, 4);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(388, 32);
            dtpDate.TabIndex = 3;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10F);
            lblDate.Location = new Point(26, 133);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(46, 23);
            lblDate.TabIndex = 2;
            lblDate.Text = "Date";
            // 
            // cmbRoom
            // 
            cmbRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoom.Font = new Font("Segoe UI", 11F);
            cmbRoom.FormattingEnabled = true;
            cmbRoom.Location = new Point(23, 77);
            cmbRoom.Margin = new Padding(3, 4, 3, 4);
            cmbRoom.Name = "cmbRoom";
            cmbRoom.Size = new Size(388, 33);
            cmbRoom.TabIndex = 1;
            // 
            // lblRoom
            // 
            lblRoom.AutoSize = true;
            lblRoom.Font = new Font("Segoe UI", 10F);
            lblRoom.Location = new Point(26, 47);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(105, 23);
            lblRoom.TabIndex = 0;
            lblRoom.Text = "Select Room";
            // 
            // grpRooms
            // 
            grpRooms.Controls.Add(dgvRooms);
            grpRooms.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpRooms.ForeColor = Color.FromArgb(11, 37, 69);
            grpRooms.Location = new Point(480, 113);
            grpRooms.Margin = new Padding(3, 4, 3, 4);
            grpRooms.Name = "grpRooms";
            grpRooms.Padding = new Padding(3, 4, 3, 4);
            grpRooms.Size = new Size(520, 553);
            grpRooms.TabIndex = 2;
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
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(11, 37, 69);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(11, 37, 69);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dgvRooms.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRooms.ColumnHeadersHeight = 36;
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRooms.EnableHeadersVisualStyles = false;
            dgvRooms.Font = new Font("Segoe UI", 9.5F);
            dgvRooms.GridColor = Color.FromArgb(224, 230, 238);
            dgvRooms.Location = new Point(11, 37);
            dgvRooms.Margin = new Padding(3, 4, 3, 4);
            dgvRooms.MultiSelect = false;
            dgvRooms.Name = "dgvRooms";
            dgvRooms.ReadOnly = true;
            dgvRooms.RowHeadersVisible = false;
            dgvRooms.RowHeadersWidth = 51;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.Size = new Size(497, 500);
            dgvRooms.TabIndex = 0;
            // 
            // BookRoomForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1029, 733);
            Controls.Add(grpRooms);
            Controls.Add(grpBooking);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "BookRoomForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Meeting Room Booking System - Book Room";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpBooking.ResumeLayout(false);
            grpBooking.PerformLayout();
            grpRooms.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpBooking;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.TextBox txtPurpose;
        private System.Windows.Forms.Label lblPurpose;
        private System.Windows.Forms.DateTimePicker dtpEndTime;
        private System.Windows.Forms.Label lblEndTime;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private System.Windows.Forms.Label lblStartTime;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cmbRoom;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.GroupBox grpRooms;
        private System.Windows.Forms.DataGridView dgvRooms;
    }
}