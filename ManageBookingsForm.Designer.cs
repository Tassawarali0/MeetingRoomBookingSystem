namespace MeetingRoom
{
    partial class ManageBookingsForm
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
            pnlHeader = new Panel();
            btnBack = new Button();
            lblTitle = new Label();
            lblFilter = new Label();
            cmbFilter = new ComboBox();
            btnRefresh = new Button();
            grpBookings = new GroupBox();
            dgvBookings = new DataGridView();
            lblInfo = new Label();
            btnApprove = new Button();
            btnReject = new Button();
            pnlHeader.SuspendLayout();
            grpBookings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).BeginInit();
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
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(29, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(247, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Bookings";
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 10F);
            lblFilter.ForeColor = Color.FromArgb(11, 37, 69);
            lblFilter.Location = new Point(29, 128);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(124, 23);
            lblFilter.TabIndex = 1;
            lblFilter.Text = "Filter by status:";
            // 
            // cmbFilter
            // 
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.Font = new Font("Segoe UI", 11F);
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Items.AddRange(new object[] { "All", "Pending", "Approved", "Rejected", "Cancelled" });
            cmbFilter.Location = new Point(160, 123);
            cmbFilter.Margin = new Padding(3, 4, 3, 4);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(205, 33);
            cmbFilter.TabIndex = 2;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(11, 37, 69);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(389, 120);
            btnRefresh.Margin = new Padding(3, 4, 3, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(137, 45);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // grpBookings
            // 
            grpBookings.Controls.Add(dgvBookings);
            grpBookings.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpBookings.ForeColor = Color.FromArgb(11, 37, 69);
            grpBookings.Location = new Point(29, 180);
            grpBookings.Margin = new Padding(3, 4, 3, 4);
            grpBookings.Name = "grpBookings";
            grpBookings.Padding = new Padding(3, 4, 3, 4);
            grpBookings.Size = new Size(971, 427);
            grpBookings.TabIndex = 4;
            grpBookings.TabStop = false;
            grpBookings.Text = "All Bookings";
            // 
            // dgvBookings
            // 
            dgvBookings.AllowUserToAddRows = false;
            dgvBookings.AllowUserToDeleteRows = false;
            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.BackgroundColor = Color.White;
            dgvBookings.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(11, 37, 69);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(11, 37, 69);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvBookings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBookings.ColumnHeadersHeight = 36;
            dgvBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBookings.EnableHeadersVisualStyles = false;
            dgvBookings.Font = new Font("Segoe UI", 9.5F);
            dgvBookings.GridColor = Color.FromArgb(224, 230, 238);
            dgvBookings.Location = new Point(11, 37);
            dgvBookings.Margin = new Padding(3, 4, 3, 4);
            dgvBookings.MultiSelect = false;
            dgvBookings.Name = "dgvBookings";
            dgvBookings.ReadOnly = true;
            dgvBookings.RowHeadersVisible = false;
            dgvBookings.RowHeadersWidth = 51;
            dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookings.Size = new Size(949, 373);
            dgvBookings.TabIndex = 0;
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Font = new Font("Segoe UI", 10F);
            lblInfo.ForeColor = Color.FromArgb(91, 107, 125);
            lblInfo.Location = new Point(29, 643);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(334, 23);
            lblInfo.TabIndex = 5;
            lblInfo.Text = "Select a booking, then approve or reject it.";
            // 
            // btnApprove
            // 
            btnApprove.BackColor = Color.FromArgb(39, 135, 79);
            btnApprove.Cursor = Cursors.Hand;
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnApprove.ForeColor = Color.White;
            btnApprove.Location = new Point(566, 627);
            btnApprove.Margin = new Padding(3, 4, 3, 4);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(206, 56);
            btnApprove.TabIndex = 6;
            btnApprove.Text = "APPROVE";
            btnApprove.UseVisualStyleBackColor = false;
            // 
            // btnReject
            // 
            btnReject.BackColor = Color.FromArgb(179, 57, 47);
            btnReject.Cursor = Cursors.Hand;
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReject.ForeColor = Color.White;
            btnReject.Location = new Point(794, 627);
            btnReject.Margin = new Padding(3, 4, 3, 4);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(206, 56);
            btnReject.TabIndex = 7;
            btnReject.Text = "REJECT";
            btnReject.UseVisualStyleBackColor = false;
            // 
            // ManageBookingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1029, 733);
            Controls.Add(btnReject);
            Controls.Add(btnApprove);
            Controls.Add(lblInfo);
            Controls.Add(grpBookings);
            Controls.Add(btnRefresh);
            Controls.Add(cmbFilter);
            Controls.Add(lblFilter);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "ManageBookingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Meeting Room Booking System - Manage Bookings";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpBookings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBookings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox grpBookings;
        private System.Windows.Forms.DataGridView dgvBookings;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;
    }
}