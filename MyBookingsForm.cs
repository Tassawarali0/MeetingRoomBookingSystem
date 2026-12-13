using System;
using System.Data;
using System.Configuration;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MeetingRoom
{
    public partial class MyBookingsForm : Form
    {
        int userId;

        string cs = ConfigurationManager
            .ConnectionStrings["MeetingRoomConnection"].ConnectionString;

        public MyBookingsForm(int id)
        {
            InitializeComponent();

            userId = id;

            // Pehle purana event hatao, phir ek dafa lagao
            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;

            btnRefresh.Click -= btnRefresh_Click;
            btnRefresh.Click += btnRefresh_Click;

            btnCancel.Click -= btnCancel_Click;
            btnCancel.Click += btnCancel_Click;

            LoadBookings();
        }

        // My Bookings load karo
        private void LoadBookings()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("sp_GetMyBookings", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", userId);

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
        private void  btnBack_Click_1(object sender, EventArgs e) { }

        // Cancel Booking Button
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking first");
                return;
            }

            int bookingId = Convert.ToInt32(
                dgvBookings.SelectedRows[0].Cells["BookingID"].Value);

            string status = dgvBookings.SelectedRows[0]
                .Cells["Status"].Value.ToString();

            if (status != "Pending")
            {
                MessageBox.Show("Only Pending bookings can be cancelled");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to cancel this booking?",
                "Confirm Cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(cs))
                    {
                        SqlCommand cmd = new SqlCommand(
                            "sp_UpdateBookingStatus", con);
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@BookingID", bookingId);
                        cmd.Parameters.AddWithValue("@Status", "Cancelled");

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Booking Cancelled Successfully");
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
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}