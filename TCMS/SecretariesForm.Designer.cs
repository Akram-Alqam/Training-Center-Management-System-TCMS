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
            ((System.ComponentModel.ISupportInitialize)dgvSecretaries).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(838, 64);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(656, 64);
            txtName.Name = "txtName";
            txtName.Size = new Size(120, 27);
            txtName.TabIndex = 1;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(651, 118);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(125, 27);
            txtAddress.TabIndex = 2;
            txtAddress.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(838, 121);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 3;
            label2.Text = "Address";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(838, 171);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 4;
            label3.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(651, 164);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(125, 27);
            txtUsername.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(651, 221);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(125, 27);
            txtPassword.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(830, 221);
            label4.Name = "label4";
            label4.Size = new Size(70, 20);
            label4.TabIndex = 7;
            label4.Text = "Password";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(724, 301);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvSecretaries
            // 
            dgvSecretaries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSecretaries.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSecretaries.GridColor = SystemColors.ActiveBorder;
            dgvSecretaries.Location = new Point(12, 35);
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
            btnUpdate.Location = new Point(656, 355);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(782, 355);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(175, 29);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "Search by Username";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += button1_Click;
            // 
            // SecretariesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(969, 482);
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
            Name = "SecretariesForm";
            Text = "SecretariesForm";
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
    }
}