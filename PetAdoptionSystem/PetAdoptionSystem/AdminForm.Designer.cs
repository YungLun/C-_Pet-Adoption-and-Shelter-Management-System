namespace PetAdoptionSystem
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            dataGridView1 = new DataGridView();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtRole = new TextBox();
            label2 = new Label();
            label3 = new Label();
            btnDelete = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnLoad = new Button();
            label4 = new Label();
            dgvReport = new DataGridView();
            btnReport = new Button();
            label5 = new Label();
            label6 = new Label();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            label7 = new Label();
            label8 = new Label();
            txtSpecies = new TextBox();
            txtGender = new TextBox();
            btnFilter = new Button();
            btnClear = new Button();
            btnBack = new Button();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(291, 34);
            label1.Name = "label1";
            label1.Size = new Size(84, 32);
            label1.TabIndex = 0;
            label1.Text = "Admin";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(93, 104);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(480, 300);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(283, 448);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(200, 39);
            txtUsername.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(283, 518);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(200, 39);
            txtPassword.TabIndex = 3;
            // 
            // txtRole
            // 
            txtRole.Location = new Point(283, 588);
            txtRole.Name = "txtRole";
            txtRole.Size = new Size(200, 39);
            txtRole.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(147, 451);
            label2.Name = "label2";
            label2.Size = new Size(121, 32);
            label2.TabIndex = 5;
            label2.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(157, 521);
            label3.Name = "label3";
            label3.Size = new Size(111, 32);
            label3.TabIndex = 6;
            label3.Text = "Password";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(527, 664);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 46);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(215, 664);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 46);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(371, 664);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(150, 46);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(59, 664);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(150, 46);
            btnLoad.TabIndex = 10;
            btnLoad.Text = "Load All";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(208, 591);
            label4.Name = "label4";
            label4.Size = new Size(60, 32);
            label4.TabIndex = 11;
            label4.Text = "Role";
            // 
            // dgvReport
            // 
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Location = new Point(999, 337);
            dgvReport.Name = "dgvReport";
            dgvReport.RowHeadersWidth = 82;
            dgvReport.Size = new Size(710, 352);
            dgvReport.TabIndex = 12;
            // 
            // btnReport
            // 
            btnReport.Location = new Point(1269, 736);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(174, 46);
            btnReport.TabIndex = 13;
            btnReport.Text = "Load Report";
            btnReport.UseVisualStyleBackColor = true;
            btnReport.Click += btnReport_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1067, 104);
            label5.Name = "label5";
            label5.Size = new Size(124, 32);
            label5.TabIndex = 14;
            label5.Text = "Start Date:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(1075, 156);
            label6.Name = "label6";
            label6.Size = new Size(116, 32);
            label6.TabIndex = 15;
            label6.Text = "End Date:";
            // 
            // dtpStart
            // 
            dtpStart.Location = new Point(1197, 104);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(400, 39);
            dtpStart.TabIndex = 16;
            // 
            // dtpEnd
            // 
            dtpEnd.Location = new Point(1197, 156);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(400, 39);
            dtpEnd.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(1091, 212);
            label7.Name = "label7";
            label7.Size = new Size(99, 32);
            label7.TabIndex = 18;
            label7.Text = "Species:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(1091, 268);
            label8.Name = "label8";
            label8.Size = new Size(97, 32);
            label8.TabIndex = 19;
            label8.Text = "Gender:";
            // 
            // txtSpecies
            // 
            txtSpecies.Location = new Point(1197, 212);
            txtSpecies.Name = "txtSpecies";
            txtSpecies.Size = new Size(200, 39);
            txtSpecies.TabIndex = 20;
            // 
            // txtGender
            // 
            txtGender.Location = new Point(1197, 268);
            txtGender.Name = "txtGender";
            txtGender.Size = new Size(200, 39);
            txtGender.TabIndex = 21;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(1447, 264);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(150, 46);
            btnFilter.TabIndex = 22;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(157, 736);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(150, 46);
            btnClear.TabIndex = 23;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(313, 736);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 46);
            btnBack.TabIndex = 24;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(469, 736);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(150, 46);
            btnExit.TabIndex = 25;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1794, 872);
            Controls.Add(btnExit);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnFilter);
            Controls.Add(txtGender);
            Controls.Add(txtSpecies);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(dtpEnd);
            Controls.Add(dtpStart);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(btnReport);
            Controls.Add(dgvReport);
            Controls.Add(label4);
            Controls.Add(btnLoad);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtRole);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Name = "AdminForm";
            Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridView1;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtRole;
        private Label label2;
        private Label label3;
        private Button btnDelete;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnLoad;
        private Label label4;
        private DataGridView dgvReport;
        private Button btnReport;
        private Label label5;
        private Label label6;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private Label label7;
        private Label label8;
        private TextBox txtSpecies;
        private TextBox txtGender;
        private Button btnFilter;
        private Button btnClear;
        private Button btnBack;
        private Button btnExit;
    }
}