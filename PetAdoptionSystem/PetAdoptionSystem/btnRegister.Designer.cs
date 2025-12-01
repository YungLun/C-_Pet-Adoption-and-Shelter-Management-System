namespace PetAdoptionSystem
{
    partial class btnRegister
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
            label2 = new Label();
            label3 = new Label();
            btnRegisterr = new Button();
            btnBack = new Button();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtConfirm = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(247, 148);
            label1.Name = "label1";
            label1.Size = new Size(121, 32);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(257, 210);
            label2.Name = "label2";
            label2.Size = new Size(111, 32);
            label2.TabIndex = 1;
            label2.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(164, 268);
            label3.Name = "label3";
            label3.Size = new Size(204, 32);
            label3.TabIndex = 2;
            label3.Text = "Confirm Password";
            // 
            // btnRegisterr
            // 
            btnRegisterr.Location = new Point(303, 346);
            btnRegisterr.Name = "btnRegisterr";
            btnRegisterr.Size = new Size(150, 46);
            btnRegisterr.TabIndex = 3;
            btnRegisterr.Text = "Register";
            btnRegisterr.UseVisualStyleBackColor = true;
            btnRegisterr.Click += btnRegisterr_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(303, 408);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 46);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(387, 145);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(200, 39);
            txtUsername.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(387, 207);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(200, 39);
            txtPassword.TabIndex = 6;
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(387, 265);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(200, 39);
            txtConfirm.TabIndex = 7;
            // 
            // btnRegister
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 512);
            Controls.Add(txtConfirm);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(btnBack);
            Controls.Add(btnRegisterr);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "btnRegister";
            Text = "btnRegister";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnRegisterr;
        private Button btnBack;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirm;
    }
}