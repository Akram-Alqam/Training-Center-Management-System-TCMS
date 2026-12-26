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
            txtName.Location = new Point(935, 36);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1124, 39);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 1;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1124, 86);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 2;
            label2.Text = "Address";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(935, 86);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(125, 27);
            txtAddress.TabIndex = 3;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(935, 135);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(125, 27);
            txtSalary.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(1124, 135);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 5;
            label3.Text = "Salary";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(1124, 231);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvTrainers
            // 
            dgvTrainers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrainers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrainers.Location = new Point(48, 12);
            dgvTrainers.Name = "dgvTrainers";
            dgvTrainers.ReadOnly = true;
            dgvTrainers.RowHeadersVisible = false;
            dgvTrainers.RowHeadersWidth = 51;
            dgvTrainers.Size = new Size(684, 295);
            dgvTrainers.TabIndex = 7;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(1038, 395);
            lblId.Name = "lblId";
            lblId.Size = new Size(22, 20);
            lblId.TabIndex = 8;
            lblId.Text = "Id";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(1143, 363);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(1124, 288);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 35);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtId
            // 
            txtId.Location = new Point(970, 365);
            txtId.Name = "txtId";
            txtId.Size = new Size(125, 27);
            txtId.TabIndex = 11;
            // 
            // lblSearchName
            // 
            lblSearchName.AutoSize = true;
            lblSearchName.Location = new Point(981, 459);
            lblSearchName.Name = "lblSearchName";
            lblSearchName.Size = new Size(114, 20);
            lblSearchName.TabIndex = 13;
            lblSearchName.Text = "Search by name";
            // 
            // txtSearchName
            // 
            txtSearchName.Location = new Point(970, 429);
            txtSearchName.Name = "txtSearchName";
            txtSearchName.Size = new Size(125, 27);
            txtSearchName.TabIndex = 14;
            // 
            // btnSearchName
            // 
            btnSearchName.Location = new Point(1143, 427);
            btnSearchName.Name = "btnSearchName";
            btnSearchName.Size = new Size(94, 29);
            btnSearchName.TabIndex = 15;
            btnSearchName.Text = "Find";
            btnSearchName.UseVisualStyleBackColor = true;
            btnSearchName.Click += btnSearchName_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(1134, 497);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(113, 29);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnShowCourses
            // 
            btnShowCourses.Location = new Point(1134, 546);
            btnShowCourses.Name = "btnShowCourses";
            btnShowCourses.Size = new Size(113, 34);
            btnShowCourses.TabIndex = 17;
            btnShowCourses.Text = "Show Courses";
            btnShowCourses.UseVisualStyleBackColor = true;
            btnShowCourses.Click += btnShowCourses_Click;
            // 
            // dgvCourses
            // 
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCourses.Location = new Point(48, 363);
            dgvCourses.Name = "dgvCourses";
            dgvCourses.RowHeadersWidth = 51;
            dgvCourses.Size = new Size(864, 302);
            dgvCourses.TabIndex = 18;
            // 
            // TrainersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1268, 800);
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
            Name = "TrainersForm";
            Text = "TrainersForm";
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