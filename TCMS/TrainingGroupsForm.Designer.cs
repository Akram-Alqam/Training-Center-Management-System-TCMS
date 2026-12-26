namespace TCMS
{
    partial class TrainingGroupsForm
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
            txtTime = new TextBox();
            txtRoom = new TextBox();
            btnAdd = new Button();
            dgvGroups = new DataGridView();
            lblTime = new Label();
            lblRoom = new Label();
            lblCourse = new Label();
            lblGroupId = new Label();
            txtGroupId = new TextBox();
            btnLoad = new Button();
            btnUpdate = new Button();
            btnCourseGroups = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGroups).BeginInit();
            SuspendLayout();
            // 
            // cmbCourse
            // 
            cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(781, 71);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(182, 28);
            cmbCourse.TabIndex = 0;
            // 
            // txtTime
            // 
            txtTime.Location = new Point(781, 134);
            txtTime.Name = "txtTime";
            txtTime.Size = new Size(182, 27);
            txtTime.TabIndex = 1;
            // 
            // txtRoom
            // 
            txtRoom.Location = new Point(781, 208);
            txtRoom.Name = "txtRoom";
            txtRoom.Size = new Size(182, 27);
            txtRoom.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(1019, 71);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(99, 29);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvGroups
            // 
            dgvGroups.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGroups.Location = new Point(12, 55);
            dgvGroups.Name = "dgvGroups";
            dgvGroups.RowHeadersWidth = 51;
            dgvGroups.Size = new Size(736, 474);
            dgvGroups.TabIndex = 4;
            dgvGroups.CellContentClick += dgvGroups_CellContentClick;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(846, 102);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(42, 20);
            lblTime.TabIndex = 5;
            lblTime.Text = "Time";
            // 
            // lblRoom
            // 
            lblRoom.AutoSize = true;
            lblRoom.Location = new Point(846, 185);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(49, 20);
            lblRoom.TabIndex = 6;
            lblRoom.Text = "Room";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(291, 18);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(54, 20);
            lblCourse.TabIndex = 7;
            lblCourse.Text = "Course";
            // 
            // lblGroupId
            // 
            lblGroupId.AutoSize = true;
            lblGroupId.Location = new Point(1124, 260);
            lblGroupId.Name = "lblGroupId";
            lblGroupId.Size = new Size(67, 20);
            lblGroupId.TabIndex = 8;
            lblGroupId.Text = "Group Id";
            // 
            // txtGroupId
            // 
            txtGroupId.Location = new Point(936, 260);
            txtGroupId.Name = "txtGroupId";
            txtGroupId.Size = new Size(182, 27);
            txtGroupId.TabIndex = 9;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(804, 260);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(124, 29);
            btnLoad.TabIndex = 10;
            btnLoad.Text = "Load by Id";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(1019, 134);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 35);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnCourseGroups
            // 
            btnCourseGroups.Location = new Point(1019, 194);
            btnCourseGroups.Name = "btnCourseGroups";
            btnCourseGroups.Size = new Size(118, 29);
            btnCourseGroups.TabIndex = 12;
            btnCourseGroups.Text = "Show course groups";
            btnCourseGroups.UseVisualStyleBackColor = true;
            btnCourseGroups.Click += btnCourseGroups_Click;
            // 
            // TrainingGroupsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1195, 567);
            Controls.Add(btnCourseGroups);
            Controls.Add(btnUpdate);
            Controls.Add(btnLoad);
            Controls.Add(txtGroupId);
            Controls.Add(lblGroupId);
            Controls.Add(lblCourse);
            Controls.Add(lblRoom);
            Controls.Add(lblTime);
            Controls.Add(dgvGroups);
            Controls.Add(btnAdd);
            Controls.Add(txtRoom);
            Controls.Add(txtTime);
            Controls.Add(cmbCourse);
            Name = "TrainingGroupsForm";
            Text = "TrainingGroupsForm";
            Load += TrainingGroupsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGroups).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCourse;
        private TextBox txtTime;
        private TextBox txtRoom;
        private Button btnAdd;
        private DataGridView dgvGroups;
        private Label lblTime;
        private Label lblRoom;
        private Label lblCourse;
        private Label lblGroupId;
        private TextBox txtGroupId;
        private Button btnLoad;
        private Button btnUpdate;
        private Button btnCourseGroups;
    }
}