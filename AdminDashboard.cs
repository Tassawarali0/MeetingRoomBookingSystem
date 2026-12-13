
using System;
using System.Data;
using System.Configuration;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MeetingRoom
{
    public partial class AdminDashboard : Form
    {
        string cs = ConfigurationManager
            .ConnectionStrings["MeetingRoomConnection"].ConnectionString;

        public AdminDashboard()
        {
            InitializeComponent();

            btnHome.Click += btnHome_Click;
            btnManageRooms.Click += btnManageRooms_Click;
            btnManageBookings.Click += btnManageBookings_Click;
            btnLogout.Click += btnLogout_Click;

            LoadDashboard();
        }

        // Load Dashboard Data
        private void LoadDashboard()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // Total Rooms
                    SqlCommand roomCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM MeetingRooms", con);

                    lblRoomsCount.Text =
                        roomCmd.ExecuteScalar().ToString();

                    // Total Bookings
                    SqlCommand bookingCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Bookings", con);

                    lblBookingsCount.Text =
                        bookingCmd.ExecuteScalar().ToString();

                    // Pending Bookings
                    SqlCommand pendingCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Bookings WHERE Status='Pending'", con);

                    lblPendingCount.Text =
                        pendingCmd.ExecuteScalar().ToString();

                    // Recent Bookings
                    string query = @"
                        SELECT TOP 10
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
                        INNER JOIN MeetingRooms R ON B.RoomID = R.RoomID
                        ORDER BY B.BookingID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvRecent.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Home Button
        private void btnHome_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        // Manage Rooms Button
        private void btnManageRooms_Click(object sender, EventArgs e)
        {
            
        }

        // Manage Bookings Button
        private void btnManageBookings_Click(object sender, EventArgs e)
        {
            ManageBookingsForm form = new ManageBookingsForm();
            form.ShowDialog();
            LoadDashboard();
        }

        // Logout Button
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void btnManageRooms_Click_1(object sender, EventArgs e)
        {
            ManageRoomsForm form = new ManageRoomsForm();
            form.ShowDialog();
            LoadDashboard();
        }
    }
}
