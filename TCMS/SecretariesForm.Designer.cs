namespace TCMS
{
    partial class SecretariesForm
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
            txtName = new TextBox();
            txtAddress = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            label4 = new Label();
            btnAdd = new Button();
            dgvSecretaries = new DataGridView();
            btnUpdate = new Button();
            btnSearch = new Button();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSecretaries).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 80);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(55, 105);
            txtName.Name = "txtName";
            txtName.Size = new Size(120, 27);
            txtName.TabIndex = 1;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(55, 170);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(125, 27);
            txtAddress.TabIndex = 2;
            txtAddress.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 145);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 3;
            label2.Text = "Address";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(55, 210);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 4;
            label3.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(55, 235);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(125, 27);
            txtUsername.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(55, 300);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(125, 27);
            txtPassword.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(55, 275);
            label4.Name = "label4";
            label4.Size = new Size(70, 20);
            label4.TabIndex = 7;
            label4.Text = "Password";
            // 
            // btnAdd
            // 
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(55, 355);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(95, 32);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvSecretaries
            // 
            dgvSecretaries.AllowUserToAddRows = false;
            dgvSecretaries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSecretaries.BackgroundColor = Color.White;
            dgvSecretaries.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSecretaries.GridColor = SystemColors.ActiveBorder;
            dgvSecretaries.Location = new Point(363, 66);
            dgvSecretaries.Name = "dgvSecretaries";
            dgvSecretaries.ReadOnly = true;
            dgvSecretaries.RowHeadersVisible = false;
            dgvSecretaries.RowHeadersWidth = 51;
            dgvSecretaries.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSecretaries.Size = new Size(594, 393);
            dgvSecretaries.TabIndex = 9;
            // 
            // btnUpdate
            // 
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Location = new Point(160, 355);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(95, 32);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnSearch
            // 
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Location = new Point(55, 397);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(200, 32);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "Search by Username";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(379, 0);
            label5.Name = "label5";
            label5.Size = new Size(317, 46);
            label5.TabIndex = 12;
            label5.Text = "TCMS - Secretaries";
            // 
            // SecretariesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(969, 482);
            Controls.Add(label5);
            Controls.Add(btnSearch);
            Controls.Add(btnUpdate);
            Controls.Add(dgvSecretaries);
            Controls.Add(btnAdd);
            Controls.Add(label4);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtAddress);
            Controls.Add(txtName);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SecretariesForm";
            Text = "TCMS - Secretaries";
            Load += SecretariesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSecretaries).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private TextBox txtAddress;
        private Label label2;
        private Label label3;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label label4;
        private Button btnAdd;
        private DataGridView dgvSecretaries;
        private Button btnUpdate;
        private Button btnSearch;
        private Label label5;
    }
}