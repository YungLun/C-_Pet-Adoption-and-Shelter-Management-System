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
using PetAdoptionSystem;

namespace PetAdoptionSystem
{
    public partial class AdminForm : Form
    {
        private int selectedUserID = -1;

        public AdminForm()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string sql = "INSERT INTO Users (Username, Password, Role) VALUES (@u, @p, @r)";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@r", txtRole.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("User Added!");
                    LoadUsers();
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    txtUsername.Text = dataGridView1.Rows[e.RowIndex].Cells["Username"].Value.ToString();
            //    txtPassword.Text = dataGridView1.Rows[e.RowIndex].Cells["Password"].Value.ToString();
            //    txtRole.Text = dataGridView1.Rows[e.RowIndex].Cells["Role"].Value.ToString();
            //}
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserID == -1)
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            string sql = "UPDATE Users SET Username=@u, Password=@p, Role=@r WHERE UserID=@id";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedUserID);
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@r", txtRole.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("User Updated!");

                    LoadUsers();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string username = dataGridView1.SelectedRows[0].Cells["Username"].Value.ToString();

                string sql = "DELETE FROM Users WHERE Username=@u";

                using (MySqlConnection conn = DB.GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("User Deleted!");
                        LoadUsers();
                    }
                }
            }

        }
        private void LoadUsers()
        {
            string sql = "SELECT * FROM Users";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void LoadAllRequests()
        {
            string sql = @"SELECT 
                        r.RequestID,
                        r.PetID,
                        p.Name AS PetName,
                        p.Species,
                        p.Gender,
                        r.UserID,
                        u.Username,
                        r.Status,
                        r.RequestDate
                   FROM Requests r
                   JOIN Pets p ON r.PetID = p.PetID
                   JOIN Users u ON r.UserID = u.UserID";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    dgvReport.DataSource = dt;
                }
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            LoadAllRequests();
        }

        private void FilterRequests()
        {
            string sql = @"SELECT 
                        r.RequestID,
                        r.PetID,
                        p.Name AS PetName,
                        p.Species,
                        p.Gender,
                        r.UserID,
                        u.Username,
                        r.Status,
                        r.RequestDate
                   FROM Requests r
                   JOIN Pets p ON r.PetID = p.PetID
                   JOIN Users u ON r.UserID = u.UserID
                   WHERE r.RequestDate BETWEEN @start AND @end";

            if (!string.IsNullOrWhiteSpace(txtSpecies.Text))
                sql += " AND p.Species = @species";

            if (!string.IsNullOrWhiteSpace(txtGender.Text))
                sql += " AND p.Gender = @gender";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {

                    cmd.Parameters.AddWithValue("@start", dtpStart.Value.Date);
                    cmd.Parameters.AddWithValue("@end", dtpEnd.Value.Date.AddDays(1).AddSeconds(-1));


                    if (!string.IsNullOrWhiteSpace(txtSpecies.Text))
                        cmd.Parameters.AddWithValue("@species", txtSpecies.Text);


                    if (!string.IsNullOrWhiteSpace(txtGender.Text))
                        cmd.Parameters.AddWithValue("@gender", txtGender.Text);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(dr);
                        dgvReport.DataSource = dt;
                    }
                }
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            FilterRequests();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedUserID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["UserID"].Value);

                txtUsername.Text = dataGridView1.Rows[e.RowIndex].Cells["Username"].Value.ToString();
                txtPassword.Text = dataGridView1.Rows[e.RowIndex].Cells["Password"].Value.ToString();
                txtRole.Text = dataGridView1.Rows[e.RowIndex].Cells["Role"].Value.ToString();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtRole.Clear();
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

