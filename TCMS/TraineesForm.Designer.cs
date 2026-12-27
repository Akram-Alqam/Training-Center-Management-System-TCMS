namespace TCMS
{
    partial class TraineesForm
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
            txtName = new TextBox();
            lblName = new Label();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblPhone = new Label();
            btnAdd = new Button();
            dgvTrainees = new DataGridView();
            txtPhone = new TextBox();
            lblId = new Label();
            btnSearch = new Button();
            btnUpdate = new Button();
            txtId = new TextBox();
            lblSearchName = new Label();
            btnSearchName = new Button();
            txtSearchName = new TextBox();
            btnShowCourses = new Button();
            dgvTraineeCourses = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTrainees).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTraineeCourses).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(709, 31);
            txtName.Name = "txtName";
            txtName.Size = new Size(188, 27);
            txtName.TabIndex = 0;
            txtName.TextChanged += textBox1_TextChanged;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(628, 34);
            lblName.Name = "lblName";
            lblName.Size = new Size(49, 20);
            lblName.TabIndex = 1;
            lblName.Text = "Name";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(628, 81);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(62, 20);
            lblAddress.TabIndex = 2;
            lblAddress.Text = "Address";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(709, 74);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(188, 27);
            txtAddress.TabIndex = 3;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(628, 125);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(50, 20);
            lblPhone.TabIndex = 5;
            lblPhone.Text = "Phone";
            // 
            // btnAdd
            // 
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(921, 65);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(104, 36);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvTrainees
            // 
            dgvTrainees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrainees.BackgroundColor = Color.White;
            dgvTrainees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrainees.Location = new Point(12, 12);
            dgvTrainees.Name = "dgvTrainees";
            dgvTrainees.ReadOnly = true;
            dgvTrainees.RowHeadersWidth = 51;
            dgvTrainees.Size = new Size(593, 508);
            dgvTrainees.TabIndex = 7;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(709, 118);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(188, 27);
            txtPhone.TabIndex = 8;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(987, 227);
            lblId.Name = "lblId";
            lblId.Size = new Size(74, 20);
            lblId.TabIndex = 9;
            lblId.Text = "Trainee Id";
            lblId.Click += label1_Click;
            // 
            // btnSearch
            // 
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Location = new Point(684, 213);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(104, 34);
            btnSearch.TabIndex = 10;
            btnSearch.Text = "Load by Id";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Location = new Point(921, 118);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(104, 36);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtId
            // 
            txtId.Location = new Point(833, 220);
            txtId.Name = "txtId";
            txtId.Size = new Size(125, 27);
            txtId.TabIndex = 12;
            // 
            // lblSearchName
            // 
            lblSearchName.AutoSize = true;
            lblSearchName.Location = new Point(964, 273);
            lblSearchName.Name = "lblSearchName";
            lblSearchName.Size = new Size(114, 20);
            lblSearchName.TabIndex = 0;
            lblSearchName.Text = "Search by name";
            // 
            // btnSearchName
            // 
            btnSearchName.FlatStyle = FlatStyle.Flat;
            btnSearchName.Location = new Point(684, 269);
            btnSearchName.Name = "btnSearchName";
            btnSearchName.Size = new Size(104, 34);
            btnSearchName.TabIndex = 13;
            btnSearchName.Text = "Filter";
            btnSearchName.UseVisualStyleBackColor = true;
            btnSearchName.Click += btnSearchName_Click;
            // 
            // txtSearchName
            // 
            txtSearchName.Location = new Point(833, 269);
            txtSearchName.Name = "txtSearchName";
            txtSearchName.Size = new Size(125, 27);
            txtSearchName.TabIndex = 14;
            // 
            // btnShowCourses
            // 
            btnShowCourses.FlatStyle = FlatStyle.Flat;
            btnShowCourses.Location = new Point(747, 526);
            btnShowCourses.Name = "btnShowCourses";
            btnShowCourses.Size = new Size(167, 29);
            btnShowCourses.TabIndex = 15;
            btnShowCourses.Text = "Show courses";
            btnShowCourses.UseVisualStyleBackColor = true;
            btnShowCourses.Click += btnShowCourses_Click;
            // 
            // dgvTraineeCourses
            // 
            dgvTraineeCourses.BackgroundColor = Color.White;
            dgvTraineeCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTraineeCourses.Location = new Point(658, 322);
            dgvTraineeCourses.Name = "dgvTraineeCourses";
            dgvTraineeCourses.RowHeadersWidth = 51;
            dgvTraineeCourses.Size = new Size(403, 198);
            dgvTraineeCourses.TabIndex = 16;
            // 
            // TraineesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1102, 567);
            Controls.Add(dgvTraineeCourses);
            Controls.Add(btnShowCourses);
            Controls.Add(txtSearchName);
            Controls.Add(btnSearchName);
            Controls.Add(lblSearchName);
            Controls.Add(txtId);
            Controls.Add(btnUpdate);
            Controls.Add(btnSearch);
            Controls.Add(lblId);
            Controls.Add(txtPhone);
            Controls.Add(dgvTrainees);
            Controls.Add(btnAdd);
            Controls.Add(lblPhone);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Name = "TraineesForm";
            Text = "Trainees";
            Load += TraineesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTrainees).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTraineeCourses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private Label lblName;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblPhone;
        private Button btnAdd;
        private DataGridView dgvTrainees;
        private TextBox txtPhone;
        private Label lblId;
        private Button btnSearch;
        private Button btnUpdate;
        private TextBox txtId;
        private Label lblSearchName;
        private Button btnSearchName;
        private TextBox txtSearchName;
        private Button btnShowCourses;
        private DataGridView dgvTraineeCourses;
    }
}