namespace TCMS
{
    partial class TrainersForm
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
            label1 = new Label();
            label2 = new Label();
            txtAddress = new TextBox();
            txtSalary = new TextBox();
            label3 = new Label();
            btnAdd = new Button();
            dgvTrainers = new DataGridView();
            lblId = new Label();
            btnSearch = new Button();
            btnUpdate = new Button();
            txtId = new TextBox();
            lblSearchName = new Label();
            txtSearchName = new TextBox();
            btnSearchName = new Button();
            btnDelete = new Button();
            btnShowCourses = new Button();
            dgvCourses = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTrainers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(1026, 120);
            txtName.Margin = new Padding(4);
            txtName.Name = "txtName";
            txtName.Size = new Size(155, 31);
            txtName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(938, 120);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 1;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(938, 181);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(77, 25);
            label2.TabIndex = 2;
            label2.Text = "Address";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(1023, 181);
            txtAddress.Margin = new Padding(4);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(155, 31);
            txtAddress.TabIndex = 3;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(1026, 242);
            txtSalary.Margin = new Padding(4);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(155, 31);
            txtSalary.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(938, 248);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 5;
            label3.Text = "Salary";
            // 
            // btnAdd
            // 
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(967, 368);
            btnAdd.Margin = new Padding(4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(118, 36);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvTrainers
            // 
            dgvTrainers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrainers.BackgroundColor = Color.White;
            dgvTrainers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrainers.Location = new Point(20, 20);
            dgvTrainers.Margin = new Padding(4);
            dgvTrainers.Name = "dgvTrainers";
            dgvTrainers.ReadOnly = true;
            dgvTrainers.RowHeadersVisible = false;
            dgvTrainers.RowHeadersWidth = 51;
            dgvTrainers.Size = new Size(680, 320);
            dgvTrainers.TabIndex = 7;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(949, 66);
            lblId.Margin = new Padding(4, 0, 4, 0);
            lblId.Name = "lblId";
            lblId.Size = new Size(28, 25);
            lblId.TabIndex = 8;
            lblId.Text = "Id";
            lblId.Click += lblId_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(1220, 66);
            btnSearch.Margin = new Padding(4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(118, 36);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Location = new Point(1108, 368);
            btnUpdate.Margin = new Padding(4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(118, 36);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtId
            // 
            txtId.Location = new Point(1026, 66);
            txtId.Margin = new Padding(4);
            txtId.Name = "txtId";
            txtId.Size = new Size(155, 31);
            txtId.TabIndex = 11;
            // 
            // lblSearchName
            // 
            lblSearchName.AutoSize = true;
            lblSearchName.Location = new Point(730, 370);
            lblSearchName.Margin = new Padding(4, 0, 4, 0);
            lblSearchName.Name = "lblSearchName";
            lblSearchName.Size = new Size(138, 25);
            lblSearchName.TabIndex = 13;
            lblSearchName.Text = "Search by name";
            // 
            // txtSearchName
            // 
            txtSearchName.Location = new Point(730, 438);
            txtSearchName.Margin = new Padding(4);
            txtSearchName.Name = "txtSearchName";
            txtSearchName.Size = new Size(155, 31);
            txtSearchName.TabIndex = 14;
            // 
            // btnSearchName
            // 
            btnSearchName.FlatStyle = FlatStyle.Flat;
            btnSearchName.Location = new Point(913, 438);
            btnSearchName.Margin = new Padding(4);
            btnSearchName.Name = "btnSearchName";
            btnSearchName.Size = new Size(118, 36);
            btnSearchName.TabIndex = 15;
            btnSearchName.Text = "Find";
            btnSearchName.UseVisualStyleBackColor = true;
            btnSearchName.Click += btnSearchName_Click;
            // 
            // btnDelete
            // 
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(1250, 370);
            btnDelete.Margin = new Padding(4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(118, 36);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnShowCourses
            // 
            btnShowCourses.FlatStyle = FlatStyle.Flat;
            btnShowCourses.Location = new Point(1088, 438);
            btnShowCourses.Margin = new Padding(4);
            btnShowCourses.Name = "btnShowCourses";
            btnShowCourses.Size = new Size(152, 36);
            btnShowCourses.TabIndex = 17;
            btnShowCourses.Text = "Show Courses";
            btnShowCourses.UseVisualStyleBackColor = true;
            btnShowCourses.Click += btnShowCourses_Click;
            // 
            // dgvCourses
            // 
            dgvCourses.BackgroundColor = Color.White;
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCourses.Location = new Point(20, 368);
            dgvCourses.Margin = new Padding(4);
            dgvCourses.Name = "dgvCourses";
            dgvCourses.RowHeadersWidth = 51;
            dgvCourses.Size = new Size(680, 310);
            dgvCourses.TabIndex = 18;
            // 
            // TrainersForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1510, 847);
            Controls.Add(dgvCourses);
            Controls.Add(btnShowCourses);
            Controls.Add(btnDelete);
            Controls.Add(btnSearchName);
            Controls.Add(txtSearchName);
            Controls.Add(lblSearchName);
            Controls.Add(txtId);
            Controls.Add(btnUpdate);
            Controls.Add(btnSearch);
            Controls.Add(lblId);
            Controls.Add(dgvTrainers);
            Controls.Add(btnAdd);
            Controls.Add(label3);
            Controls.Add(txtSalary);
            Controls.Add(txtAddress);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtName);
            Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "TrainersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trainers";
            Load += TrainersForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTrainers).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private Label label1;
        private Label label2;
        private TextBox txtAddress;
        private TextBox txtSalary;
        private Label label3;
        private Button btnAdd;
        private DataGridView dgvTrainers;
        private Label lblId;
        private Button btnSearch;
        private Button btnUpdate;
        private TextBox txtId;
        private Label lblSearchName;
        private TextBox txtSearchName;
        private Button btnSearchName;
        private Button btnDelete;
        private Button btnShowCourses;
        private DataGridView dgvCourses;
    }
}