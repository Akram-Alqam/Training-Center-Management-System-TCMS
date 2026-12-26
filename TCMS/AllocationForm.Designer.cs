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
            cmbCourse.Location = new Point(602, 77);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(145, 28);
            cmbCourse.TabIndex = 0;
            // 
            // btnUnassigned
            // 
            btnUnassigned.Location = new Point(602, 150);
            btnUnassigned.Name = "btnUnassigned";
            btnUnassigned.Size = new Size(150, 29);
            btnUnassigned.TabIndex = 1;
            btnUnassigned.Text = "Show unassigned";
            btnUnassigned.UseVisualStyleBackColor = true;
            btnUnassigned.Click += btnUnassigned_Click;
            // 
            // dgvAllocation
            // 
            dgvAllocation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAllocation.Location = new Point(26, 44);
            dgvAllocation.Name = "dgvAllocation";
            dgvAllocation.RowHeadersWidth = 51;
            dgvAllocation.Size = new Size(527, 460);
            dgvAllocation.TabIndex = 2;
            // 
            // txtTraineeId
            // 
            txtTraineeId.Location = new Point(602, 213);
            txtTraineeId.Name = "txtTraineeId";
            txtTraineeId.Size = new Size(159, 27);
            txtTraineeId.TabIndex = 3;
            // 
            // txtGroupId
            // 
            txtGroupId.Location = new Point(602, 266);
            txtGroupId.Name = "txtGroupId";
            txtGroupId.Size = new Size(159, 27);
            txtGroupId.TabIndex = 4;
            // 
            // lblTraineeId
            // 
            lblTraineeId.AutoSize = true;
            lblTraineeId.Location = new Point(802, 213);
            lblTraineeId.Name = "lblTraineeId";
            lblTraineeId.Size = new Size(74, 20);
            lblTraineeId.TabIndex = 5;
            lblTraineeId.Text = "Trainee Id";
            // 
            // lblGroupId
            // 
            lblGroupId.AutoSize = true;
            lblGroupId.Location = new Point(813, 266);
            lblGroupId.Name = "lblGroupId";
            lblGroupId.Size = new Size(67, 20);
            lblGroupId.TabIndex = 6;
            lblGroupId.Text = "Group Id";
            // 
            // btnAssign
            // 
            btnAssign.Location = new Point(615, 331);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(94, 29);
            btnAssign.TabIndex = 7;
            btnAssign.Text = "Assign";
            btnAssign.UseVisualStyleBackColor = true;
            btnAssign.Click += btnAssign_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(746, 331);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(94, 30);
            btnRemove.TabIndex = 8;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnGroupTrainees
            // 
            btnGroupTrainees.Location = new Point(645, 387);
            btnGroupTrainees.Name = "btnGroupTrainees";
            btnGroupTrainees.Size = new Size(172, 29);
            btnGroupTrainees.TabIndex = 9;
            btnGroupTrainees.Text = "Show group trainees";
            btnGroupTrainees.UseVisualStyleBackColor = true;
            btnGroupTrainees.Click += btnGroupTrainees_Click;
            // 
            // btnTraineeGroups
            // 
            btnTraineeGroups.Location = new Point(645, 435);
            btnTraineeGroups.Name = "btnTraineeGroups";
            btnTraineeGroups.Size = new Size(172, 30);
            btnTraineeGroups.TabIndex = 10;
            btnTraineeGroups.Text = "Show trainee group";
            btnTraineeGroups.UseVisualStyleBackColor = true;
            btnTraineeGroups.Click += btnTraineeGroups_Click;
            // 
            // AllocationForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(942, 546);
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