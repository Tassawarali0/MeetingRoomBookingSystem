
using System;
using System.Data;
using System.Configuration;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MeetingRoom
{
    public partial class ManageBookingsForm : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["MeetingRoomConnection"].ConnectionString;

        public ManageBookingsForm()
        {
            InitializeComponent();

            btnBack.Click += btnBack_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnApprove.Click += btnApprove_Click;
            btnReject.Click += btnReject_Click;
            cmbFilter.SelectedIndexChanged += cmbFilter_SelectedIndexChanged;

            LoadBookings();
        }

        // Load All Bookings
        private void LoadBookings()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = @"
                        SELECT
                            B.BookingID,
                            U.FullName,
                            R.RoomName,
                            B.BookingDate,
                            B.StartTime,
                            B.EndTime,
                            B.Purpose,
                            B.Status
                        FROM Bookings B
                        INNER JOIN Users U ON B.UserID = U.UserID
                        INNER JOIN MeetingRooms R ON B.RoomID = R.RoomID";

                    if (cmbFilter.Text != "All" && cmbFilter.Text != "")
                    {
                        query += " WHERE B.Status = @Status";
                    }

                    query += " ORDER BY B.BookingID DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    if (cmbFilter.Text != "All" && cmbFilter.Text != "")
                    {
                        cmd.Parameters.AddWithValue("@Status", cmbFilter.Text);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);
                    dgvBookings.DataSource = dt;

                    lblInfo.Text = "Total Bookings: " + dt.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Refresh Button
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBookings();
        }

        // Filter Booking
        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBookings();
        }

        // Approve Booking
        private void btnApprove_Click(object sender, EventArgs e)
        {
            UpdateBookingStatus("Approved");
        }

        // Reject Booking
        private void btnReject_Click(object sender, EventArgs e)
        {
            UpdateBookingStatus("Rejected");
        }

        // Update Status
        private void UpdateBookingStatus(string status)
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking first");
                return;
            }

            int bookingID = Convert.ToInt32(
                dgvBookings.SelectedRows[0].Cells["BookingID"].Value);

            string currentStatus = dgvBookings.SelectedRows[0]
                .Cells["Status"].Value.ToString();

            if (currentStatus != "Pending")
            {
                MessageBox.Show("Only Pending bookings can be updated");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to " + status + " this booking?",
                "Confirm Action",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(cs))
                    {
                        SqlCommand cmd = new SqlCommand("sp_UpdateBookingStatus", con);
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@BookingID", bookingID);
                        cmd.Parameters.AddWithValue("@Status", status);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Booking " + status + " Successfully");

                    LoadBookings();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // Back Button
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
