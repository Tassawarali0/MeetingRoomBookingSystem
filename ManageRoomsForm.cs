
using System;
using System.Data;
using System.Configuration;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MeetingRoom
{
    public partial class ManageRoomsForm : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["MeetingRoomConnection"].ConnectionString;

        public ManageRoomsForm()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnBack.Click += btnBack_Click;
            dgvRooms.CellClick += dgvRooms_CellClick;

            LoadRooms();
        }

        // Load All Rooms
        private void LoadRooms()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("sp_GetRooms", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);
                    dgvRooms.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Add Room
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtRoomName.Text.Trim() == "" ||
                txtCapacity.Text.Trim() == "" ||
                txtLocation.Text.Trim() == "" ||
                txtDescription.Text.Trim() == "" ||
                cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            int capacity;

            if (!int.TryParse(txtCapacity.Text, out capacity) || capacity <= 0)
            {
                MessageBox.Show("Please enter a valid capacity");
                return;
            }

            bool available = cmbStatus.Text == "Available";

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("sp_AddRoom", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RoomName", txtRoomName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Capacity", capacity);
                    cmd.Parameters.AddWithValue("@Location", txtLocation.Text.Trim());
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@IsAvailable", available);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Room Added Successfully");
                ClearFields();
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Update Room
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtRoomID.Text == "")
            {
                MessageBox.Show("Please select a room first");
                return;
            }

            if (txtRoomName.Text.Trim() == "" ||
                txtCapacity.Text.Trim() == "" ||
                txtLocation.Text.Trim() == "" ||
                txtDescription.Text.Trim() == "" ||
                cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            int roomID, capacity;

            if (!int.TryParse(txtRoomID.Text, out roomID) ||
                !int.TryParse(txtCapacity.Text, out capacity) ||
                capacity <= 0)
            {
                MessageBox.Show("Please enter valid room details");
                return;
            }

            bool available = cmbStatus.Text == "Available";

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("sp_UpdateRoom", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RoomID", roomID);
                    cmd.Parameters.AddWithValue("@RoomName", txtRoomName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Capacity", capacity);
                    cmd.Parameters.AddWithValue("@Location", txtLocation.Text.Trim());
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@IsAvailable", available);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Room Updated Successfully");
                ClearFields();
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Delete Room
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtRoomID.Text == "")
            {
                MessageBox.Show("Please select a room first");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this room?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(cs))
                    {
                        SqlCommand cmd = new SqlCommand("sp_DeleteRoom", con);
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@RoomID", Convert.ToInt32(txtRoomID.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Room Deleted Successfully");
                    ClearFields();
                    LoadRooms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Room cannot be deleted if it has existing bookings.\n" + ex.Message);
                }
            }
        }

        // Select Room From DataGridView
        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRooms.Rows[e.RowIndex];

                txtRoomID.Text = row.Cells["RoomID"].Value.ToString();
                txtRoomName.Text = row.Cells["RoomName"].Value.ToString();
                txtCapacity.Text = row.Cells["Capacity"].Value.ToString();
                txtLocation.Text = row.Cells["Location"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value.ToString();

                bool available = Convert.ToBoolean(row.Cells["IsAvailable"].Value);

                cmbStatus.Text = available ? "Available" : "Unavailable";
            }
        }

        // Clear Fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtRoomID.Clear();
            txtRoomName.Clear();
            txtCapacity.Clear();
            txtLocation.Clear();
            txtDescription.Clear();
            cmbStatus.SelectedIndex = -1;
            dgvRooms.ClearSelection();
        }

        // Back Button
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
