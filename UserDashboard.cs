using System;
using System.Data;
using System.Configuration;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MeetingRoom
{
    public partial class UserDashboard : Form
    {
        int userId;
        string fullName;
        string email;
        string role;

        string cs = ConfigurationManager
            .ConnectionStrings["MeetingRoomConnection"].ConnectionString;

        public UserDashboard(int id, string name, string userEmail, string userRole)
        {
            InitializeComponent();

            userId = id;
            fullName = name;
            email = userEmail;
            role = userRole;

            // Pehle purana event hatao (-=), phir ek dafa lagao (+=)
            // Is se handler kabhi 2 dafa nahi judega
            btnHome.Click -= btnHome_Click;
            btnHome.Click += btnHome_Click;

            btnBookRoom.Click -= btnBookRoom_Click;
            btnBookRoom.Click += btnBookRoom_Click;

            btnMyBookings.Click -= btnMyBookings_Click;
            btnMyBookings.Click += btnMyBookings_Click;

            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
        }

        private void UserDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + fullName;
            lblProfileName.Text = "Name: " + fullName;
            lblProfileEmail.Text = "Email: " + email;
            lblProfileRole.Text = "Role: " + role;

            RefreshDashboard();
        }

        // Dashboard ki saari information dobara load karta hai
        private void RefreshDashboard()
        {
            LoadRooms();
            LoadBookings();
        }

        // Rooms load karo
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
                    lblRoomsCount.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rooms Error: " + ex.Message);
            }
        }

        // Total aur Pending bookings load karo
        private void LoadBookings()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    SqlCommand totalCmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM Bookings
                          WHERE UserID = @UserID
                          AND Status <> 'Cancelled'", con);
                    totalCmd.Parameters.AddWithValue("@UserID", userId);
                    int total = Convert.ToInt32(totalCmd.ExecuteScalar());

                    SqlCommand pendingCmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM Bookings
                          WHERE UserID = @UserID
                          AND Status = 'Pending'", con);
                    pendingCmd.Parameters.AddWithValue("@UserID", userId);
                    int pending = Convert.ToInt32(pendingCmd.ExecuteScalar());

                    lblBookingsCount.Text = total.ToString();
                    lblPendingCount.Text = pending.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bookings Error: " + ex.Message);
            }
        }

        // Home Button
        private void btnHome_Click(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        // Book Room Button
        private void btnBookRoom_Click(object sender, EventArgs e)
        {
            BookRoomForm form = new BookRoomForm(userId);
            form.ShowDialog(this);   // jab tak form band na ho, yahin ruka rahega
            form.Dispose();

            RefreshDashboard();      // form band hone ke baad labels update
        }

        // My Bookings Button
        private void btnMyBookings_Click(object sender, EventArgs e)
        {
            MyBookingsForm form = new MyBookingsForm(userId);
            form.ShowDialog(this);
            form.Dispose();

            RefreshDashboard();
        }

        // Logout Button
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.Show();

                this.Close();
            }
        }
    }
}