using MySql.Data.MySqlClient;

namespace PetAdoptionSystem
{
    public partial class Form1 : Form
    {
        public static int LoggedInUserID;

        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            string sql = "SELECT * FROM Users WHERE Username=@u AND Password=@p";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            Form1.LoggedInUserID = Convert.ToInt32(dr["UserID"]);
                            string role = dr["Role"].ToString();

                            if (role == "Admin")
                            {
                                AdminForm f = new AdminForm();
                                f.Show();
                            }
                            else if (role == "Staff")
                            {
                                StaffForm f = new StaffForm();
                                f.Show();
                            }
                            else if (role == "Adopter")
                            {
                                AdopterForm f = new AdopterForm();
                                f.Show();
                            }

                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.");
                        }
                    }
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            btnRegister reg = new btnRegister();  
            reg.Show();
            this.Hide();
        }
    }
}
