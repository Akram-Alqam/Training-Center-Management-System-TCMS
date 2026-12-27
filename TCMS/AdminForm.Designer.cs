namespace TCMS
{
    partial class AdminForm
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
            btnLogout = new Button();
            btnSecretaries = new Button();
            btnTrainers = new Button();
            btnCourses = new Button();
            btnReports = new Button();
            lblAdminDashboard = new Label();
            SuspendLayout();
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.LightGray;
            btnLogout.ForeColor = Color.Black;
            btnLogout.Location = new Point(333, 354);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(115, 39);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnSecretaries
            // 
            btnSecretaries.BackColor = Color.LightGray;
            btnSecretaries.FlatStyle = FlatStyle.Flat;
            btnSecretaries.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSecretaries.ForeColor = Color.Black;
            btnSecretaries.Location = new Point(333, 91);
            btnSecretaries.Name = "btnSecretaries";
            btnSecretaries.Size = new Size(115, 39);
            btnSecretaries.TabIndex = 1;
            btnSecretaries.Text = "Secretaries";
            btnSecretaries.UseVisualStyleBackColor = false;
            btnSecretaries.Click += btnSecretaries_Click;
            // 
            // btnTrainers
            // 
            btnTrainers.BackColor = Color.LightGray;
            btnTrainers.FlatStyle = FlatStyle.Flat;
            btnTrainers.Font = new Font("Segoe UI", 10.8F);
            btnTrainers.ForeColor = Color.Black;
            btnTrainers.Location = new Point(333, 153);
            btnTrainers.Name = "btnTrainers";
            btnTrainers.Size = new Size(115, 39);
            btnTrainers.TabIndex = 2;
            btnTrainers.Text = "Trainers";
            btnTrainers.UseVisualStyleBackColor = false;
            btnTrainers.Click += btnTrainers_Click;
            // 
            // btnCourses
            // 
            btnCourses.BackColor = Color.LightGray;
            btnCourses.FlatStyle = FlatStyle.Flat;
            btnCourses.Font = new Font("Segoe UI", 10.8F);
            btnCourses.ForeColor = Color.Black;
            btnCourses.Location = new Point(333, 216);
            btnCourses.Name = "btnCourses";
            btnCourses.Size = new Size(115, 39);
            btnCourses.TabIndex = 3;
            btnCourses.Text = "Courses";
            btnCourses.UseVisualStyleBackColor = false;
            btnCourses.Click += btnCourses_Click;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.LightGray;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 10.8F);
            btnReports.ForeColor = Color.Black;
            btnReports.Location = new Point(333, 282);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(115, 39);
            btnReports.TabIndex = 4;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // lblAdminDashboard
            // 
            lblAdminDashboard.AutoSize = true;
            lblAdminDashboard.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdminDashboard.Location = new Point(238, 26);
            lblAdminDashboard.Name = "lblAdminDashboard";
            lblAdminDashboard.Size = new Size(309, 46);
            lblAdminDashboard.TabIndex = 5;
            lblAdminDashboard.Text = "Admin Dashboard";
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblAdminDashboard);
            Controls.Add(btnReports);
            Controls.Add(btnCourses);
            Controls.Add(btnTrainers);
            Controls.Add(btnSecretaries);
            Controls.Add(btnLogout);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TCMS - Admin";
            Load += AdminForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogout;
        private Button btnSecretaries;
        private Button btnTrainers;
        private Button btnCourses;
        private Button btnReports;
        private Label lblAdminDashboard;
    }
}