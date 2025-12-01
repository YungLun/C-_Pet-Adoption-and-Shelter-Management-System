using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PetAdoptionSystem
{
    public partial class StaffForm : Form
    {
        public StaffForm()
        {
            InitializeComponent();
            LoadPendingRequests();
        }

        private void LoadPets()
        {
            string sql = "SELECT * FROM Pets";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    dgvPets.DataSource = dt;
                }
            }
        }

        private void btnLoadPets_Click(object sender, EventArgs e)
        {
            LoadPets();
        }

        private void StaffForm_Load(object sender, EventArgs e)
        {

        }

        private void dgvPets_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    txtPetID.Text = dgvPets.Rows[e.RowIndex].Cells["PetID"].Value.ToString();
            //    txtName.Text = dgvPets.Rows[e.RowIndex].Cells["Name"].Value.ToString();
            //    txtSpecies.Text = dgvPets.Rows[e.RowIndex].Cells["Species"].Value.ToString();
            //    txtBreed.Text = dgvPets.Rows[e.RowIndex].Cells["Breed"].Value.ToString();
            //    txtAge.Text = dgvPets.Rows[e.RowIndex].Cells["Age"].Value.ToString();
            //    txtGender.Text = dgvPets.Rows[e.RowIndex].Cells["Gender"].Value.ToString();
            //    txtLocation.Text = dgvPets.Rows[e.RowIndex].Cells["Location"].Value.ToString();
            //    txtDescription.Text = dgvPets.Rows[e.RowIndex].Cells["Description"].Value.ToString();

            //    chkAvailable.Checked = dgvPets.Rows[e.RowIndex].Cells["Available"].Value.ToString() == "1";
            //}
        }

        private void btnAddPet_Click(object sender, EventArgs e)
        {
            string sql = "INSERT INTO Pets (Name, Species, Breed, Age, Gender, Location, Description, Available) VALUES (@n, @s, @b, @a, @g, @l, @d, @av)";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@s", txtSpecies.Text);
                    cmd.Parameters.AddWithValue("@b", txtBreed.Text);
                    cmd.Parameters.AddWithValue("@a", txtAge.Text);
                    cmd.Parameters.AddWithValue("@g", txtGender.Text);
                    cmd.Parameters.AddWithValue("@l", txtLocation.Text);
                    cmd.Parameters.AddWithValue("@d", txtDescription.Text);
                    cmd.Parameters.AddWithValue("@av", chkAvailable.Checked ? 1 : 0);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Pet Added!");
                    LoadPets();
                }
            }

        }

        private void btnUpdatePet_Click(object sender, EventArgs e)
        {
            string sql = "UPDATE Pets SET Name = @n, Species = @s, Breed = @b, Age = @a, Gender = @g, Location = @l, Description = @d, Available = @av WHERE PetID = @id";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtPetID.Text);
                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@s", txtSpecies.Text);
                    cmd.Parameters.AddWithValue("@b", txtBreed.Text);
                    cmd.Parameters.AddWithValue("@a", txtAge.Text);
                    cmd.Parameters.AddWithValue("@g", txtGender.Text);
                    cmd.Parameters.AddWithValue("@l", txtLocation.Text);
                    cmd.Parameters.AddWithValue("@d", txtDescription.Text);
                    cmd.Parameters.AddWithValue("@av", chkAvailable.Checked ? 1 : 0);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Pet Updated!");
                    LoadPets();
                }
            }

        }

        private void btnDeletePet_Click(object sender, EventArgs e)
        {
            if (dgvPets.SelectedRows.Count > 0)
            {
                string petId = dgvPets.SelectedRows[0].Cells["PetID"].Value.ToString();

                string sql = "DELETE FROM Pets WHERE PetID=@id";

                using (MySqlConnection conn = DB.GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", petId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Pet Deleted!");
                        LoadPets();
                    }
                }
            }

        }

        private void dgvPets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtPetID.Text = dgvPets.Rows[e.RowIndex].Cells["PetID"].Value.ToString();
                txtName.Text = dgvPets.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                txtSpecies.Text = dgvPets.Rows[e.RowIndex].Cells["Species"].Value.ToString();
                txtBreed.Text = dgvPets.Rows[e.RowIndex].Cells["Breed"].Value.ToString();
                txtAge.Text = dgvPets.Rows[e.RowIndex].Cells["Age"].Value.ToString();
                txtGender.Text = dgvPets.Rows[e.RowIndex].Cells["Gender"].Value.ToString();
                txtLocation.Text = dgvPets.Rows[e.RowIndex].Cells["Location"].Value.ToString();
                txtDescription.Text = dgvPets.Rows[e.RowIndex].Cells["Description"].Value.ToString();

                chkAvailable.Checked = dgvPets.Rows[e.RowIndex].Cells["Available"].Value.ToString() == "1";
            }
        }

        private void LoadPendingRequests()
        {
            string sql = "SELECT * FROM Requests WHERE Status = 'Pending'";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    dgvRequests.DataSource = dt;
                }
            }
        }

        private void dgvRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtRequestID.Text = dgvRequests.Rows[e.RowIndex].Cells["RequestID"].Value.ToString();
                txtRequestPetID.Text = dgvRequests.Rows[e.RowIndex].Cells["PetID"].Value.ToString();
                txtRequestUserID.Text = dgvRequests.Rows[e.RowIndex].Cells["UserID"].Value.ToString();
            }
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRequestID.Text))
            {
                MessageBox.Show("Please select a request first.");
                return;
            }

            string sql = "UPDATE Requests SET Status = 'Approved' WHERE RequestID = @id";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtRequestID.Text);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Request approved!");

            LoadPendingRequests();
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRequestID.Text))
            {
                MessageBox.Show("Please select a request first.");
                return;
            }

            string sql = "UPDATE Requests SET Status = 'Rejected' WHERE RequestID = @id";

            using (MySqlConnection conn = DB.GetConnection())
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtRequestID.Text);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Request rejected!");

            LoadPendingRequests();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPetID.Clear();
            txtName.Clear();
            txtSpecies.Clear();
            txtBreed.Clear();
            txtAge.Clear();
            txtGender.Clear();
            txtLocation.Clear();
            txtDescription.Clear();
            chkAvailable.Checked = false;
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
