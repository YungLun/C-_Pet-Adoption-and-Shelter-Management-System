namespace PetAdoptionSystem
{
    partial class AdopterForm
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
            dgvAvailablePets = new DataGridView();
            label2 = new Label();
            txtSelectedPetID = new TextBox();
            btnSubmit = new Button();
            label3 = new Label();
            dgvMyRequests = new DataGridView();
            label4 = new Label();
            btnBack = new Button();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAvailablePets).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMyRequests).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(327, 32);
            label1.Name = "label1";
            label1.Size = new Size(100, 32);
            label1.TabIndex = 0;
            label1.Text = "Adopter";
            // 
            // dgvAvailablePets
            // 
            dgvAvailablePets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvailablePets.Location = new Point(153, 96);
            dgvAvailablePets.Name = "dgvAvailablePets";
            dgvAvailablePets.RowHeadersWidth = 82;
            dgvAvailablePets.Size = new Size(480, 300);
            dgvAvailablePets.TabIndex = 1;
            dgvAvailablePets.CellClick += dgvAvailablePets_CellClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(173, 534);
            label2.Name = "label2";
            label2.Size = new Size(175, 32);
            label2.TabIndex = 2;
            label2.Text = "Selected Pet ID";
            // 
            // txtSelectedPetID
            // 
            txtSelectedPetID.Location = new Point(367, 534);
            txtSelectedPetID.Name = "txtSelectedPetID";
            txtSelectedPetID.ReadOnly = true;
            txtSelectedPetID.Size = new Size(200, 39);
            txtSelectedPetID.TabIndex = 3;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(291, 618);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(150, 46);
            btnSubmit.TabIndex = 4;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(153, 442);
            label3.Name = "label3";
            label3.Size = new Size(477, 32);
            label3.TabIndex = 5;
            label3.Text = "Select a pet from the list and click \"Submit\"";
            // 
            // dgvMyRequests
            // 
            dgvMyRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMyRequests.Location = new Point(937, 96);
            dgvMyRequests.Name = "dgvMyRequests";
            dgvMyRequests.RowHeadersWidth = 82;
            dgvMyRequests.Size = new Size(480, 300);
            dgvMyRequests.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(1053, 32);
            label4.Name = "label4";
            label4.Size = new Size(215, 32);
            label4.TabIndex = 7;
            label4.Text = "Adoption Requests";
            // 
            // btnBack
            // 
            btnBack.Location = new Point(1025, 504);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 46);
            btnBack.TabIndex = 8;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(1193, 504);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(150, 46);
            btnExit.TabIndex = 9;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // AdopterForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1532, 726);
            Controls.Add(btnExit);
            Controls.Add(btnBack);
            Controls.Add(label4);
            Controls.Add(dgvMyRequests);
            Controls.Add(label3);
            Controls.Add(btnSubmit);
            Controls.Add(txtSelectedPetID);
            Controls.Add(label2);
            Controls.Add(dgvAvailablePets);
            Controls.Add(label1);
            Name = "AdopterForm";
            Text = "AdopterForm";
            ((System.ComponentModel.ISupportInitialize)dgvAvailablePets).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMyRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvAvailablePets;
        private Label label2;
        private TextBox txtSelectedPetID;
        private Button btnSubmit;
        private Label label3;
        private DataGridView dgvMyRequests;
        private Label label4;
        private Button btnBack;
        private Button btnExit;
    }
}