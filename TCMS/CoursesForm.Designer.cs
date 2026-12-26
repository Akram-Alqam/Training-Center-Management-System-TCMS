namespace TCMS
{
    partial class CoursesForm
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
            txtTitle = new TextBox();
            txtDescription = new TextBox();
            txtFee = new TextBox();
            cmbTrainer = new ComboBox();
            btnAdd = new Button();
            dgvCourses = new DataGridView();
            lblTrainer = new Label();
            lblFee = new Label();
            lblDescription = new Label();
            lblTitle = new Label();
            txtId = new TextBox();
            lblId = new Label();
            btnSearch = new Button();
            btnUpdate = new Button();
            lblSearchTitle = new Label();
            btnSearchTitle = new Button();
            txtSearchTitle = new TextBox();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            SuspendLayout();
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(911, 35);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(149, 27);
            txtTitle.TabIndex = 0;
            txtTitle.TextChanged += textBox1_TextChanged;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(913, 90);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(149, 27);
            txtDescription.TabIndex = 1;
            txtDescription.TextChanged += txtDescription_TextChanged;
            // 
            // txtFee
            // 
            txtFee.Location = new Point(911, 138);
            txtFee.Name = "txtFee";
            txtFee.Size = new Size(149, 27);
            txtFee.TabIndex = 2;
            txtFee.TextChanged += txtFee_TextChanged;
            // 
            // cmbTrainer
            // 
            cmbTrainer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTrainer.FormattingEnabled = true;
            cmbTrainer.Location = new Point(909, 190);
            cmbTrainer.Name = "cmbTrainer";
            cmbTrainer.Size = new Size(151, 28);
            cmbTrainer.TabIndex = 3;
            cmbTrainer.SelectedIndexChanged += cmbTrainer_SelectedIndexChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(930, 278);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvCourses
            // 
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCourses.Location = new Point(12, 12);
            dgvCourses.Name = "dgvCourses";
            dgvCourses.RowHeadersWidth = 51;
            dgvCourses.Size = new Size(864, 499);
            dgvCourses.TabIndex = 5;
            dgvCourses.CellContentClick += dgvCourses_CellContentClick;
            // 
            // lblTrainer
            // 
            lblTrainer.AutoSize = true;
            lblTrainer.Location = new Point(951, 240);
            lblTrainer.Name = "lblTrainer";
            lblTrainer.Size = new Size(54, 20);
            lblTrainer.TabIndex = 6;
            lblTrainer.Text = "Trainer";
            lblTrainer.Click += lblTrainer_Click;
            // 
            // lblFee
            // 
            lblFee.AutoSize = true;
            lblFee.Location = new Point(1139, 145);
            lblFee.Name = "lblFee";
            lblFee.Size = new Size(32, 20);
            lblFee.TabIndex = 7;
            lblFee.Text = "Fee";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(1122, 90);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(85, 20);
            lblDescription.TabIndex = 8;
            lblDescription.Text = "Description";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(1139, 38);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(38, 20);
            lblTitle.TabIndex = 9;
            lblTitle.Text = "Title";
            // 
            // txtId
            // 
            txtId.Location = new Point(1040, 390);
            txtId.Name = "txtId";
            txtId.Size = new Size(147, 27);
            txtId.TabIndex = 10;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(1102, 354);
            lblId.Name = "lblId";
            lblId.Size = new Size(22, 20);
            lblId.TabIndex = 11;
            lblId.Text = "Id";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(930, 390);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 35);
            btnSearch.TabIndex = 12;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(932, 326);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(92, 37);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // lblSearchTitle
            // 
            lblSearchTitle.AutoSize = true;
            lblSearchTitle.Location = new Point(1056, 433);
            lblSearchTitle.Name = "lblSearchTitle";
            lblSearchTitle.Size = new Size(103, 20);
            lblSearchTitle.TabIndex = 14;
            lblSearchTitle.Text = "Search by title";
            // 
            // btnSearchTitle
            // 
            btnSearchTitle.Location = new Point(930, 461);
            btnSearchTitle.Name = "btnSearchTitle";
            btnSearchTitle.Size = new Size(94, 29);
            btnSearchTitle.TabIndex = 15;
            btnSearchTitle.Text = "Find";
            btnSearchTitle.UseVisualStyleBackColor = true;
            btnSearchTitle.Click += btnSearchTitle_Click;
            // 
            // txtSearchTitle
            // 
            txtSearchTitle.Location = new Point(1040, 463);
            txtSearchTitle.Name = "txtSearchTitle";
            txtSearchTitle.Size = new Size(147, 27);
            txtSearchTitle.TabIndex = 16;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(932, 513);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 17;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // CoursesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1233, 567);
            Controls.Add(btnDelete);
            Controls.Add(txtSearchTitle);
            Controls.Add(btnSearchTitle);
            Controls.Add(lblSearchTitle);
            Controls.Add(btnUpdate);
            Controls.Add(btnSearch);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Controls.Add(lblFee);
            Controls.Add(lblTrainer);
            Controls.Add(dgvCourses);
            Controls.Add(btnAdd);
            Controls.Add(cmbTrainer);
            Controls.Add(txtFee);
            Controls.Add(txtDescription);
            Controls.Add(txtTitle);
            Name = "CoursesForm";
            Text = "CoursesForm";
            Load += CoursesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitle;
        private TextBox txtDescription;
        private TextBox txtFee;
        private ComboBox cmbTrainer;
        private Button btnAdd;
        private DataGridView dgvCourses;
        private Label lblTrainer;
        private Label lblFee;
        private Label lblDescription;
        private Label lblTitle;
        private TextBox txtId;
        private Label lblId;
        private Button btnSearch;
        private Button btnUpdate;
        private Label lblSearchTitle;
        private Button btnSearchTitle;
        private TextBox txtSearchTitle;
        private Button btnDelete;
    }
}