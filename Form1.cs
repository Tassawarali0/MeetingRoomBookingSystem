using System;
using System.Data;
using System.Configuration;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
namespace MeetingRoom
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {




            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (email == "" || password == "")
            {
                MessageBox.Show("Please enter Email and Password");
                return;
            }

            string cs = ConfigurationManager.ConnectionStrings["MeetingRoomConnection"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("sp_LoginUser", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);

                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        int id = Convert.ToInt32(dr["UserID"]);
                        string name = dr["FullName"].ToString();
                        string userEmail = dr["Email"].ToString();
                        string role = dr["Role"].ToString();

                        dr.Close();

                        MessageBox.Show("Welcome " + name);

                        if (role == "Admin")
                        {
                            AdminDashboard admin = new AdminDashboard();
                            admin.Show();
                        }
                        else
                        {
                            UserDashboard user = new UserDashboard(
                                id, name, userEmail, role);

                            user.Show();
                        }

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Email or Password");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        
        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm register = new RegisterForm();
            register.Show();
            this.Hide();
        }
    }
}
    

