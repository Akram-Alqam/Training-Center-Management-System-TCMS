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
            cmbCourse.Location = new Point(1026, 111);
            cmbCourse.Margin = new Padding(4, 4, 4, 4);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(226, 33);
            cmbCourse.TabIndex = 0;
            // 
            // txtTime
            // 
            txtTime.Location = new Point(1026, 186);
            txtTime.Margin = new Padding(4, 4, 4, 4);
            txtTime.Name = "txtTime";
            txtTime.Size = new Size(226, 31);
            txtTime.TabIndex = 1;
            // 
            // txtRoom
            // 
            txtRoom.Location = new Point(1026, 244);
            txtRoom.Margin = new Padding(4, 4, 4, 4);
            txtRoom.Name = "txtRoom";
            txtRoom.Size = new Size(226, 31);
            txtRoom.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.LightGray;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(1026, 339);
            btnAdd.Margin = new Padding(4, 4, 4, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(124, 36);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvGroups
            // 
            dgvGroups.BackgroundColor = Color.White;
            dgvGroups.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGroups.Location = new Point(15, 69);
            dgvGroups.Margin = new Padding(4, 4, 4, 4);
            dgvGroups.Name = "dgvGroups";
            dgvGroups.RowHeadersWidth = 51;
            dgvGroups.Size = new Size(920, 592);
            dgvGroups.TabIndex = 4;
            dgvGroups.CellContentClick += dgvGroups_CellContentClick;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(958, 186);
            lblTime.Margin = new Padding(4, 0, 4, 0);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(50, 25);
            lblTime.TabIndex = 5;
            lblTime.Text = "Time";
            // 
            // lblRoom
            // 
            lblRoom.AutoSize = true;
            lblRoom.Location = new Point(958, 248);
            lblRoom.Margin = new Padding(4, 0, 4, 0);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(60, 25);
            lblRoom.TabIndex = 6;
            lblRoom.Text = "Room";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.BackColor = Color.LightGray;
            lblCourse.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCourse.Location = new Point(393, 88);
            lblCourse.Margin = new Padding(4, 0, 4, 0);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(111, 41);
            lblCourse.TabIndex = 7;
            lblCourse.Text = "Course";
            // 
            // lblGroupId
            // 
            lblGroupId.AutoSize = true;
            lblGroupId.Location = new Point(1311, 528);
            lblGroupId.Margin = new Padding(4, 0, 4, 0);
            lblGroupId.Name = "lblGroupId";
            lblGroupId.Size = new Size(83, 25);
            lblGroupId.TabIndex = 8;
            lblGroupId.Text = "Group Id";
            // 
            // txtGroupId
            // 
            txtGroupId.Location = new Point(1026, 519);
            txtGroupId.Margin = new Padding(4, 4, 4, 4);
            txtGroupId.Name = "txtGroupId";
            txtGroupId.Size = new Size(226, 31);
            txtGroupId.TabIndex = 9;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.LightGray;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Location = new Point(1052, 588);
            btnLoad.Margin = new Padding(4, 4, 4, 4);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(155, 36);
            btnLoad.TabIndex = 10;
            btnLoad.Text = "Load by Id";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.LightGray;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Location = new Point(1192, 339);
            btnUpdate.Margin = new Padding(4, 4, 4, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(124, 36);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnCourseGroups
            // 
            btnCourseGroups.BackColor = Color.LightGray;
            btnCourseGroups.FlatStyle = FlatStyle.Flat;
            btnCourseGroups.Location = new Point(1106, 418);
            btnCourseGroups.Margin = new Padding(4, 4, 4, 4);
            btnCourseGroups.Name = "btnCourseGroups";
            btnCourseGroups.Size = new Size(148, 36);
            btnCourseGroups.TabIndex = 12;
            btnCourseGroups.Text = "Show course groups";
            btnCourseGroups.UseVisualStyleBackColor = false;
            btnCourseGroups.Click += btnCourseGroups_Click;
            // 
            // TrainingGroupsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1501, 712);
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
            Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 4, 4, 4);
            Name = "TrainingGroupsForm";
            Text = "Training Groups";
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