
namespace MeetingRoom
{
    partial class ManageRoomsForm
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
            grpDetails = new GroupBox();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            cmbStatus = new ComboBox();
            lblStatus = new Label();
            txtDescription = new TextBox();
            lblDescription = new Label();
            txtLocation = new TextBox();
            lblLocation = new Label();
            txtCapacity = new TextBox();
            lblCapacity = new Label();
            txtRoomName = new TextBox();
            lblRoomName = new Label();
            txtRoomID = new TextBox();
            lblRoomID = new Label();
            grpRooms = new GroupBox();
            dgvRooms = new DataGridView();
            pnlHeader.SuspendLayout();
            grpDetails.SuspendLayout();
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
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(29, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(216, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Rooms";
            // 
            // grpDetails
            // 
            grpDetails.Controls.Add(btnClear);
            grpDetails.Controls.Add(btnDelete);
            grpDetails.Controls.Add(btnUpdate);
            grpDetails.Controls.Add(btnAdd);
            grpDetails.Controls.Add(cmbStatus);
            grpDetails.Controls.Add(lblStatus);
            grpDetails.Controls.Add(txtDescription);
            grpDetails.Controls.Add(lblDescription);
            grpDetails.Controls.Add(txtLocation);
            grpDetails.Controls.Add(lblLocation);
            grpDetails.Controls.Add(txtCapacity);
            grpDetails.Controls.Add(lblCapacity);
            grpDetails.Controls.Add(txtRoomName);
            grpDetails.Controls.Add(lblRoomName);
            grpDetails.Controls.Add(txtRoomID);
            grpDetails.Controls.Add(lblRoomID);
            grpDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpDetails.ForeColor = Color.FromArgb(11, 37, 69);
            grpDetails.Location = new Point(29, 113);
            grpDetails.Margin = new Padding(3, 4, 3, 4);
            grpDetails.Name = "grpDetails";
            grpDetails.Padding = new Padding(3, 4, 3, 4);
            grpDetails.Size = new Size(377, 593);
            grpDetails.TabIndex = 1;
            grpDetails.TabStop = false;
            grpDetails.Text = "Room Details";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(143, 193, 227);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(11, 37, 69);
            btnClear.Location = new Point(194, 547);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(160, 40);
            btnClear.TabIndex = 0;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(179, 57, 47);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(23, 547);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(160, 40);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(31, 111, 178);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(194, 500);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(160, 40);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(11, 37, 69);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(23, 500);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(160, 40);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 11F);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Available", "Unavailable" });
            cmbStatus.Location = new Point(23, 444);
            cmbStatus.Margin = new Padding(3, 4, 3, 4);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(331, 33);
            cmbStatus.TabIndex = 4;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F);
            lblStatus.Location = new Point(26, 413);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(56, 23);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status";
            // 
            // txtDescription
            // 
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 11F);
            txtDescription.Location = new Point(23, 368);
            txtDescription.Margin = new Padding(3, 4, 3, 4);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(331, 32);
            txtDescription.TabIndex = 6;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.Location = new Point(26, 337);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(96, 23);
            lblDescription.TabIndex = 7;
            lblDescription.Text = "Description";
            // 
            // txtLocation
            // 
            txtLocation.BorderStyle = BorderStyle.FixedSingle;
            txtLocation.Font = new Font("Segoe UI", 11F);
            txtLocation.Location = new Point(23, 292);
            txtLocation.Margin = new Padding(3, 4, 3, 4);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(331, 32);
            txtLocation.TabIndex = 8;
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Font = new Font("Segoe UI", 10F);
            lblLocation.Location = new Point(26, 261);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(75, 23);
            lblLocation.TabIndex = 9;
            lblLocation.Text = "Location";
            // 
            // txtCapacity
            // 
            txtCapacity.BorderStyle = BorderStyle.FixedSingle;
            txtCapacity.Font = new Font("Segoe UI", 11F);
            txtCapacity.Location = new Point(23, 216);
            txtCapacity.Margin = new Padding(3, 4, 3, 4);
            txtCapacity.Name = "txtCapacity";
            txtCapacity.Size = new Size(331, 32);
            txtCapacity.TabIndex = 10;
            // 
            // lblCapacity
            // 
            lblCapacity.AutoSize = true;
            lblCapacity.Font = new Font("Segoe UI", 10F);
            lblCapacity.Location = new Point(26, 185);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(75, 23);
            lblCapacity.TabIndex = 11;
            lblCapacity.Text = "Capacity";
            // 
            // txtRoomName
            // 
            txtRoomName.BorderStyle = BorderStyle.FixedSingle;
            txtRoomName.Font = new Font("Segoe UI", 11F);
            txtRoomName.Location = new Point(23, 140);
            txtRoomName.Margin = new Padding(3, 4, 3, 4);
            txtRoomName.Name = "txtRoomName";
            txtRoomName.Size = new Size(331, 32);
            txtRoomName.TabIndex = 12;
            // 
            // lblRoomName
            // 
            lblRoomName.AutoSize = true;
            lblRoomName.Font = new Font("Segoe UI", 10F);
            lblRoomName.Location = new Point(26, 109);
            lblRoomName.Name = "lblRoomName";
            lblRoomName.Size = new Size(106, 23);
            lblRoomName.TabIndex = 13;
            lblRoomName.Text = "Room Name";
            // 
            // txtRoomID
            // 
            txtRoomID.BackColor = Color.FromArgb(240, 244, 248);
            txtRoomID.BorderStyle = BorderStyle.FixedSingle;
            txtRoomID.Font = new Font("Segoe UI", 11F);
            txtRoomID.Location = new Point(23, 64);
            txtRoomID.Margin = new Padding(3, 4, 3, 4);
            txtRoomID.Name = "txtRoomID";
            txtRoomID.ReadOnly = true;
            txtRoomID.Size = new Size(331, 32);
            txtRoomID.TabIndex = 14;
            // 
            // lblRoomID
            // 
            lblRoomID.AutoSize = true;
            lblRoomID.Font = new Font("Segoe UI", 10F);
            lblRoomID.Location = new Point(26, 33);
            lblRoomID.Name = "lblRoomID";
            lblRoomID.Size = new Size(127, 23);
            lblRoomID.TabIndex = 15;
            lblRoomID.Text = "Room ID (auto)";
            // 
            // grpRooms
            // 
            grpRooms.Controls.Add(dgvRooms);
            grpRooms.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpRooms.ForeColor = Color.FromArgb(11, 37, 69);
            grpRooms.Location = new Point(423, 113);
            grpRooms.Margin = new Padding(3, 4, 3, 4);
            grpRooms.Name = "grpRooms";
            grpRooms.Padding = new Padding(3, 4, 3, 4);
            grpRooms.Size = new Size(577, 593);
            grpRooms.TabIndex = 2;
            grpRooms.TabStop = false;
            grpRooms.Text = "All Rooms";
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
            dgvRooms.Size = new Size(554, 540);
            dgvRooms.TabIndex = 0;
            // 
            // ManageRoomsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1029, 733);
            Controls.Add(grpRooms);
            Controls.Add(grpDetails);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "ManageRoomsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Meeting Room Booking System - Manage Rooms";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpDetails.ResumeLayout(false);
            grpDetails.PerformLayout();
            grpRooms.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtCapacity;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.TextBox txtRoomName;
        private System.Windows.Forms.Label lblRoomName;
        private System.Windows.Forms.TextBox txtRoomID;
        private System.Windows.Forms.Label lblRoomID;
        private System.Windows.Forms.GroupBox grpRooms;
        private System.Windows.Forms.DataGridView dgvRooms;
    }
}
