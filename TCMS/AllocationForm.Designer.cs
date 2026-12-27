namespace TCMS
{
    partial class AllocationForm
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
            cmbCourse = new ComboBox();
            btnUnassigned = new Button();
            dgvAllocation = new DataGridView();
            txtTraineeId = new TextBox();
            txtGroupId = new TextBox();
            lblTraineeId = new Label();
            lblGroupId = new Label();
            btnAssign = new Button();
            btnRemove = new Button();
            btnGroupTrainees = new Button();
            btnTraineeGroups = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAllocation).BeginInit();
            SuspendLayout();
            // 
            // cmbCourse
            // 
            cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(752, 96);
            cmbCourse.Margin = new Padding(4, 4, 4, 4);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(198, 33);
            cmbCourse.TabIndex = 0;
            // 
            // btnUnassigned
            // 
            btnUnassigned.BackColor = Color.LightGray;
            btnUnassigned.FlatStyle = FlatStyle.Flat;
            btnUnassigned.Font = new Font("Segoe UI", 10.8F);
            btnUnassigned.ForeColor = Color.Black;
            btnUnassigned.Location = new Point(752, 188);
            btnUnassigned.Margin = new Padding(4, 4, 4, 4);
            btnUnassigned.Name = "btnUnassigned";
            btnUnassigned.Size = new Size(188, 36);
            btnUnassigned.TabIndex = 1;
            btnUnassigned.Text = "Show unassigned";
            btnUnassigned.UseVisualStyleBackColor = false;
            btnUnassigned.Click += btnUnassigned_Click;
            // 
            // dgvAllocation
            // 
            dgvAllocation.BackgroundColor = Color.White;
            dgvAllocation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAllocation.Location = new Point(32, 55);
            dgvAllocation.Margin = new Padding(4, 4, 4, 4);
            dgvAllocation.Name = "dgvAllocation";
            dgvAllocation.RowHeadersWidth = 51;
            dgvAllocation.Size = new Size(659, 575);
            dgvAllocation.TabIndex = 2;
            // 
            // txtTraineeId
            // 
            txtTraineeId.Location = new Point(823, 266);
            txtTraineeId.Margin = new Padding(4, 4, 4, 4);
            txtTraineeId.Name = "txtTraineeId";
            txtTraineeId.Size = new Size(198, 31);
            txtTraineeId.TabIndex = 3;
            // 
            // txtGroupId
            // 
            txtGroupId.Location = new Point(823, 321);
            txtGroupId.Margin = new Padding(4, 4, 4, 4);
            txtGroupId.Name = "txtGroupId";
            txtGroupId.Size = new Size(198, 31);
            txtGroupId.TabIndex = 4;
            // 
            // lblTraineeId
            // 
            lblTraineeId.AutoSize = true;
            lblTraineeId.Location = new Point(710, 266);
            lblTraineeId.Margin = new Padding(4, 0, 4, 0);
            lblTraineeId.Name = "lblTraineeId";
            lblTraineeId.Size = new Size(87, 25);
            lblTraineeId.TabIndex = 5;
            lblTraineeId.Text = "Trainee Id";
            // 
            // lblGroupId
            // 
            lblGroupId.AutoSize = true;
            lblGroupId.Location = new Point(714, 321);
            lblGroupId.Margin = new Padding(4, 0, 4, 0);
            lblGroupId.Name = "lblGroupId";
            lblGroupId.Size = new Size(83, 25);
            lblGroupId.TabIndex = 6;
            lblGroupId.Text = "Group Id";
            // 
            // btnAssign
            // 
            btnAssign.BackColor = Color.LightGray;
            btnAssign.FlatStyle = FlatStyle.Flat;
            btnAssign.Font = new Font("Segoe UI", 10.8F);
            btnAssign.ForeColor = Color.Black;
            btnAssign.Location = new Point(769, 414);
            btnAssign.Margin = new Padding(4, 4, 4, 4);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(118, 36);
            btnAssign.TabIndex = 7;
            btnAssign.Text = "Assign";
            btnAssign.UseVisualStyleBackColor = false;
            btnAssign.Click += btnAssign_Click;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.LightGray;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Segoe UI", 10.8F);
            btnRemove.ForeColor = Color.Black;
            btnRemove.Location = new Point(932, 414);
            btnRemove.Margin = new Padding(4, 4, 4, 4);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(118, 38);
            btnRemove.TabIndex = 8;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnGroupTrainees
            // 
            btnGroupTrainees.BackColor = Color.LightGray;
            btnGroupTrainees.FlatStyle = FlatStyle.Flat;
            btnGroupTrainees.Font = new Font("Segoe UI", 10.8F);
            btnGroupTrainees.ForeColor = Color.Black;
            btnGroupTrainees.Location = new Point(806, 484);
            btnGroupTrainees.Margin = new Padding(4, 4, 4, 4);
            btnGroupTrainees.Name = "btnGroupTrainees";
            btnGroupTrainees.Size = new Size(215, 36);
            btnGroupTrainees.TabIndex = 9;
            btnGroupTrainees.Text = "Show group trainees";
            btnGroupTrainees.UseVisualStyleBackColor = false;
            btnGroupTrainees.Click += btnGroupTrainees_Click;
            // 
            // btnTraineeGroups
            // 
            btnTraineeGroups.BackColor = Color.LightGray;
            btnTraineeGroups.FlatStyle = FlatStyle.Flat;
            btnTraineeGroups.Font = new Font("Segoe UI", 10.8F);
            btnTraineeGroups.ForeColor = Color.Black;
            btnTraineeGroups.Location = new Point(806, 544);
            btnTraineeGroups.Margin = new Padding(4, 4, 4, 4);
            btnTraineeGroups.Name = "btnTraineeGroups";
            btnTraineeGroups.Size = new Size(215, 38);
            btnTraineeGroups.TabIndex = 10;
            btnTraineeGroups.Text = "Show trainee group";
            btnTraineeGroups.UseVisualStyleBackColor = false;
            btnTraineeGroups.Click += btnTraineeGroups_Click;
            // 
            // AllocationForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 682);
            Controls.Add(btnTraineeGroups);
            Controls.Add(btnGroupTrainees);
            Controls.Add(btnRemove);
            Controls.Add(btnAssign);
            Controls.Add(lblGroupId);
            Controls.Add(lblTraineeId);
            Controls.Add(txtGroupId);
            Controls.Add(txtTraineeId);
            Controls.Add(dgvAllocation);
            Controls.Add(btnUnassigned);
            Controls.Add(cmbCourse);
            Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 4, 4, 4);
            Name = "AllocationForm";
            Text = "AllocationForm";
            Load += AllocationForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAllocation).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCourse;
        private Button btnUnassigned;
        private DataGridView dgvAllocation;
        private TextBox txtTraineeId;
        private TextBox txtGroupId;
        private Label lblTraineeId;
        private Label lblGroupId;
        private Button btnAssign;
        private Button btnRemove;
        private Button btnGroupTrainees;
        private Button btnTraineeGroups;
    }
}