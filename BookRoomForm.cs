using System;
using System.Data;
using System.Configuration;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MeetingRoom
{
    public partial class BookRoomForm : Form
    {
        int userId;

        string cs = ConfigurationManager
            .ConnectionStrings["MeetingRoomConnection"].ConnectionString;

        public BookRoomForm(int id)
        {
            InitializeComponent();

            userId = id;

            // Pehle purana event hatao, phir ek dafa lagao
            btnBook.Click -= btnBook_Click;
            btnBook.Click += btnBook_Click;

            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;

            LoadRooms();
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

                    cmbRoom.DataSource = dt.Copy();
                    cmbRoom.DisplayMember = "RoomName";
                    cmbRoom.ValueMember = "RoomID";
                    cmbRoom.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Book Room Button
        private void btnBook_Click(object sender, EventArgs e)
        {
            if (cmbRoom.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a room");
                return;
            }

            if (txtPurpose.Text.Trim() == "")
            {
                MessageBox.Show("Please enter purpose");
                return;
            }

            if (dtpEndTime.Value.TimeOfDay <= dtpStartTime.Value.TimeOfDay)
            {
                MessageBox.Show("End time must be greater than start time");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("sp_BookRoom", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@RoomID", SqlDbType.Int).Value =
                        Convert.ToInt32(cmbRoom.SelectedValue);
                    cmd.Parameters.Add("@BookingDate", SqlDbType.Date).Value =
                        dtpDate.Value.Date;
                    cmd.Parameters.Add("@StartTime", SqlDbType.Time).Value =
                        dtpStartTime.Value.TimeOfDay;
                    cmd.Parameters.Add("@EndTime", SqlDbType.Time).Value =
                        dtpEndTime.Value.TimeOfDay;
                    cmd.Parameters.Add("@Purpose", SqlDbType.VarChar, 200).Value =
                        txtPurpose.Text.Trim();

                    con.Open();

                    string result = cmd.ExecuteScalar().ToString();

                    MessageBox.Show(result);

                    if (result == "Booking Successful")
                    {
                        txtPurpose.Clear();
                        cmbRoom.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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