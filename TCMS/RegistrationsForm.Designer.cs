namespace TCMS
{
    partial class RegistrationsForm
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
            txtTraineeId = new TextBox();
            lblTraineeId = new Label();
            cmbCourse = new ComboBox();
            btnRegister = new Button();
            dgvRegistrations = new DataGridView();
            btnCourseTrainees = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRegistrations).BeginInit();
            SuspendLayout();
            // 
            // txtTraineeId
            // 
            txtTraineeId.Location = new Point(624, 77);
            txtTraineeId.Name = "txtTraineeId";
            txtTraineeId.Size = new Size(125, 27);
            txtTraineeId.TabIndex = 0;
            // 
            // lblTraineeId
            // 
            lblTraineeId.AutoSize = true;
            lblTraineeId.Location = new Point(656, 36);
            lblTraineeId.Name = "lblTraineeId";
            lblTraineeId.Size = new Size(74, 20);
            lblTraineeId.TabIndex = 1;
            lblTraineeId.Text = "Trainee Id";
            lblTraineeId.Click += label1_Click;
            // 
            // cmbCourse
            // 
            cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(624, 132);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(174, 28);
            cmbCourse.TabIndex = 2;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(655, 193);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(94, 29);
            btnRegister.TabIndex = 3;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // dgvRegistrations
            // 
            dgvRegistrations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRegistrations.Location = new Point(12, 36);
            dgvRegistrations.Name = "dgvRegistrations";
            dgvRegistrations.RowHeadersWidth = 51;
            dgvRegistrations.Size = new Size(567, 435);
            dgvRegistrations.TabIndex = 4;
            // 
            // btnCourseTrainees
            // 
            btnCourseTrainees.Location = new Point(639, 252);
            btnCourseTrainees.Name = "btnCourseTrainees";
            btnCourseTrainees.Size = new Size(205, 43);
            btnCourseTrainees.TabIndex = 5;
            btnCourseTrainees.Text = "Show course trainees";
            btnCourseTrainees.UseVisualStyleBackColor = true;
            btnCourseTrainees.Click += btnCourseTrainees_Click;
            // 
            // RegistrationsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(952, 503);
            Controls.Add(btnCourseTrainees);
            Controls.Add(dgvRegistrations);
            Controls.Add(btnRegister);
            Controls.Add(cmbCourse);
            Controls.Add(lblTraineeId);
            Controls.Add(txtTraineeId);
            Name = "RegistrationsForm";
            Text = "RegistrationsForm";
            Load += RegistrationsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRegistrations).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTraineeId;
        private Label lblTraineeId;
        private ComboBox cmbCourse;
        private Button btnRegister;
        private DataGridView dgvRegistrations;
        private Button btnCourseTrainees;
    }
}