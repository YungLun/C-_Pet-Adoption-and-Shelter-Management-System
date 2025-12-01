namespace PetAdoptionSystem
{
    partial class StaffForm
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
            dgvPets = new DataGridView();
            label2 = new Label();
            txtPetID = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtName = new TextBox();
            txtSpecies = new TextBox();
            txtBreed = new TextBox();
            label6 = new Label();
            txtDescription = new TextBox();
            chkAvailable = new CheckBox();
            btnLoadPets = new Button();
            btnAddPet = new Button();
            btnUpdatePet = new Button();
            btnDeletePet = new Button();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            txtAge = new TextBox();
            txtGender = new TextBox();
            txtLocation = new TextBox();
            dgvRequests = new DataGridView();
            label10 = new Label();
            txtRequestID = new TextBox();
            txtRequestPetID = new TextBox();
            label11 = new Label();
            label12 = new Label();
            txtRequestUserID = new TextBox();
            btnApprove = new Button();
            btnReject = new Button();
            btnClear = new Button();
            btnBack = new Button();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPets).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(507, 20);
            label1.Name = "label1";
            label1.Size = new Size(62, 32);
            label1.TabIndex = 0;
            label1.Text = "Staff";
            // 
            // dgvPets
            // 
            dgvPets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPets.Location = new Point(51, 74);
            dgvPets.Name = "dgvPets";
            dgvPets.RowHeadersWidth = 82;
            dgvPets.Size = new Size(1094, 300);
            dgvPets.TabIndex = 1;
            dgvPets.CellClick += dgvPets_CellClick;
            dgvPets.CellContentClick += dgvPets_CellContentClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(139, 420);
            label2.Name = "label2";
            label2.Size = new Size(77, 32);
            label2.TabIndex = 2;
            label2.Text = "Pet ID";
            // 
            // txtPetID
            // 
            txtPetID.Location = new Point(233, 417);
            txtPetID.Name = "txtPetID";
            txtPetID.ReadOnly = true;
            txtPetID.Size = new Size(200, 39);
            txtPetID.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(138, 484);
            label3.Name = "label3";
            label3.Size = new Size(78, 32);
            label3.TabIndex = 4;
            label3.Text = "Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(122, 531);
            label4.Name = "label4";
            label4.Size = new Size(94, 32);
            label4.TabIndex = 5;
            label4.Text = "Species";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(138, 580);
            label5.Name = "label5";
            label5.Size = new Size(76, 32);
            label5.TabIndex = 6;
            label5.Text = "Breed";
            // 
            // txtName
            // 
            txtName.Location = new Point(233, 484);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 39);
            txtName.TabIndex = 7;
            // 
            // txtSpecies
            // 
            txtSpecies.Location = new Point(233, 533);
            txtSpecies.Name = "txtSpecies";
            txtSpecies.Size = new Size(200, 39);
            txtSpecies.TabIndex = 8;
            // 
            // txtBreed
            // 
            txtBreed.Location = new Point(233, 581);
            txtBreed.Name = "txtBreed";
            txtBreed.Size = new Size(200, 39);
            txtBreed.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(81, 640);
            label6.Name = "label6";
            label6.Size = new Size(135, 32);
            label6.TabIndex = 10;
            label6.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(233, 640);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(688, 150);
            txtDescription.TabIndex = 11;
            // 
            // chkAvailable
            // 
            chkAvailable.AutoSize = true;
            chkAvailable.Location = new Point(611, 420);
            chkAvailable.Name = "chkAvailable";
            chkAvailable.Size = new Size(142, 36);
            chkAvailable.TabIndex = 12;
            chkAvailable.Text = "Available";
            chkAvailable.UseVisualStyleBackColor = true;
            // 
            // btnLoadPets
            // 
            btnLoadPets.Location = new Point(995, 406);
            btnLoadPets.Name = "btnLoadPets";
            btnLoadPets.Size = new Size(150, 46);
            btnLoadPets.TabIndex = 13;
            btnLoadPets.Text = "Load Pets";
            btnLoadPets.UseVisualStyleBackColor = true;
            btnLoadPets.Click += btnLoadPets_Click;
            // 
            // btnAddPet
            // 
            btnAddPet.Location = new Point(995, 510);
            btnAddPet.Name = "btnAddPet";
            btnAddPet.Size = new Size(150, 46);
            btnAddPet.TabIndex = 14;
            btnAddPet.Text = "Add";
            btnAddPet.UseVisualStyleBackColor = true;
            btnAddPet.Click += btnAddPet_Click;
            // 
            // btnUpdatePet
            // 
            btnUpdatePet.Location = new Point(995, 458);
            btnUpdatePet.Name = "btnUpdatePet";
            btnUpdatePet.Size = new Size(150, 46);
            btnUpdatePet.TabIndex = 15;
            btnUpdatePet.Text = "Update";
            btnUpdatePet.UseVisualStyleBackColor = true;
            btnUpdatePet.Click += btnUpdatePet_Click;
            // 
            // btnDeletePet
            // 
            btnDeletePet.Location = new Point(995, 563);
            btnDeletePet.Name = "btnDeletePet";
            btnDeletePet.Size = new Size(150, 46);
            btnDeletePet.TabIndex = 16;
            btnDeletePet.Text = "Delete";
            btnDeletePet.UseVisualStyleBackColor = true;
            btnDeletePet.Click += btnDeletePet_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(583, 484);
            label7.Name = "label7";
            label7.Size = new Size(56, 32);
            label7.TabIndex = 17;
            label7.Text = "Age";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(547, 531);
            label8.Name = "label8";
            label8.Size = new Size(92, 32);
            label8.TabIndex = 18;
            label8.Text = "Gender";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(535, 580);
            label9.Name = "label9";
            label9.Size = new Size(104, 32);
            label9.TabIndex = 19;
            label9.Text = "Location";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(645, 484);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(200, 39);
            txtAge.TabIndex = 20;
            // 
            // txtGender
            // 
            txtGender.Location = new Point(645, 533);
            txtGender.Name = "txtGender";
            txtGender.Size = new Size(200, 39);
            txtGender.TabIndex = 21;
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(645, 581);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(200, 39);
            txtLocation.TabIndex = 22;
            // 
            // dgvRequests
            // 
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.Location = new Point(1441, 116);
            dgvRequests.Name = "dgvRequests";
            dgvRequests.RowHeadersWidth = 82;
            dgvRequests.Size = new Size(480, 300);
            dgvRequests.TabIndex = 23;
            dgvRequests.CellClick += dgvRequests_CellClick;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(1470, 445);
            label10.Name = "label10";
            label10.Size = new Size(129, 32);
            label10.TabIndex = 24;
            label10.Text = "Request ID";
            // 
            // txtRequestID
            // 
            txtRequestID.Location = new Point(1642, 442);
            txtRequestID.Name = "txtRequestID";
            txtRequestID.ReadOnly = true;
            txtRequestID.Size = new Size(200, 39);
            txtRequestID.TabIndex = 25;
            // 
            // txtRequestPetID
            // 
            txtRequestPetID.Location = new Point(1642, 503);
            txtRequestPetID.Name = "txtRequestPetID";
            txtRequestPetID.ReadOnly = true;
            txtRequestPetID.Size = new Size(200, 39);
            txtRequestPetID.TabIndex = 26;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(1522, 506);
            label11.Name = "label11";
            label11.Size = new Size(77, 32);
            label11.TabIndex = 27;
            label11.Text = "Pet ID";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(1508, 563);
            label12.Name = "label12";
            label12.Size = new Size(91, 32);
            label12.TabIndex = 28;
            label12.Text = "User ID";
            // 
            // txtRequestUserID
            // 
            txtRequestUserID.Location = new Point(1642, 560);
            txtRequestUserID.Name = "txtRequestUserID";
            txtRequestUserID.ReadOnly = true;
            txtRequestUserID.Size = new Size(200, 39);
            txtRequestUserID.TabIndex = 29;
            // 
            // btnApprove
            // 
            btnApprove.Location = new Point(1610, 654);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(150, 46);
            btnApprove.TabIndex = 30;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = true;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnReject
            // 
            btnReject.Location = new Point(1610, 724);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(150, 46);
            btnReject.TabIndex = 31;
            btnReject.Text = "Reject";
            btnReject.UseVisualStyleBackColor = true;
            btnReject.Click += btnReject_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(995, 640);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(150, 46);
            btnClear.TabIndex = 32;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(995, 692);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 46);
            btnBack.TabIndex = 33;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(995, 744);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(150, 46);
            btnExit.TabIndex = 34;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // StaffForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2018, 852);
            Controls.Add(btnExit);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnReject);
            Controls.Add(btnApprove);
            Controls.Add(txtRequestUserID);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(txtRequestPetID);
            Controls.Add(txtRequestID);
            Controls.Add(label10);
            Controls.Add(dgvRequests);
            Controls.Add(txtLocation);
            Controls.Add(txtGender);
            Controls.Add(txtAge);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(btnDeletePet);
            Controls.Add(btnUpdatePet);
            Controls.Add(btnAddPet);
            Controls.Add(btnLoadPets);
            Controls.Add(chkAvailable);
            Controls.Add(txtDescription);
            Controls.Add(label6);
            Controls.Add(txtBreed);
            Controls.Add(txtSpecies);
            Controls.Add(txtName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtPetID);
            Controls.Add(label2);
            Controls.Add(dgvPets);
            Controls.Add(label1);
            Name = "StaffForm";
            Text = "StaffForm";
            Load += StaffForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPets).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvPets;
        private Label label2;
        private TextBox txtPetID;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtName;
        private TextBox txtSpecies;
        private TextBox txtBreed;
        private Label label6;
        private TextBox txtDescription;
        private CheckBox chkAvailable;
        private Button btnLoadPets;
        private Button btnAddPet;
        private Button btnUpdatePet;
        private Button btnDeletePet;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox txtAge;
        private TextBox txtGender;
        private TextBox txtLocation;
        private DataGridView dgvRequests;
        private Label label10;
        private TextBox txtRequestID;
        private TextBox txtRequestPetID;
        private Label label11;
        private Label label12;
        private TextBox txtRequestUserID;
        private Button btnApprove;
        private Button btnReject;
        private Button btnClear;
        private Button btnBack;
        private Button btnExit;
    }
}