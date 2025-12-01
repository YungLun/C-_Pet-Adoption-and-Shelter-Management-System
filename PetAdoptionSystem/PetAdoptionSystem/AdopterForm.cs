using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PetAdoptionSystem
{
    public partial class AdopterForm : Form
    {
        public AdopterForm()
        {
            InitializeComponent();
            LoadAvailablePets();
            LoadMyRequests();
        }

        private void LoadAvailablePets()
        {
            string sql = "SELECT PetID, Name, Species, Breed, Age, Gender, Location, Description FROM Pets WHERE Available = 1";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    dgvAvailablePets.DataSource = dt;
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSelectedPetID.Text))
            {
                MessageBox.Show("Please select a pet first.");
                return;
            }

            int petId = int.Parse(txtSelectedPetID.Text);
            int userId = Form1.LoggedInUserID;

            string sql = "INSERT INTO Requests (PetID, UserID, Status, RequestDate) VALUES (@pet, @user, @status, @date)";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@pet", petId);
                    cmd.Parameters.AddWithValue("@user", userId);
                    cmd.Parameters.AddWithValue("@status", "Pending");
                    cmd.Parameters.AddWithValue("@date", DateTime.Now);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Request Submitted!");
                    LoadMyRequests();
                }
            }
        }

        private void dgvAvailablePets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtSelectedPetID.Text = dgvAvailablePets.Rows[e.RowIndex].Cells["PetID"].Value.ToString();
            }
        }

        private void LoadMyRequests()
        {
            int userId = Form1.LoggedInUserID;

            string sql = "SELECT RequestID, PetID, Status, RequestDate FROM Requests WHERE UserID = @uid";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(dr);
                        dgvMyRequests.DataSource = dt;
                    }
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
