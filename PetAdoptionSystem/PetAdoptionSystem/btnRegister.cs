using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PetAdoptionSystem
{
    public partial class btnRegister : Form
    {
        public btnRegister()
        {
            InitializeComponent();
        }

        private void btnRegisterr_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            string checkSql = "SELECT * FROM Users WHERE Username = @u";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();

                using (MySqlCommand checkCmd = new MySqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@u", username);

                    using (MySqlDataReader dr = checkCmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            MessageBox.Show("Username already exists.");
                            return;
                        }
                    }
                }

                string insertSql = "INSERT INTO Users (Username, Password, Role) VALUES (@u, @p, 'Adopter')";

                using (MySqlCommand cmd = new MySqlCommand(insertSql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registration successful! You can now log in.");

                    Form1 login = new Form1();
                    login.Show();
                    this.Close();
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }
    }
}
