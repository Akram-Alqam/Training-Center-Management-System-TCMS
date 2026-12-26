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
            SuspendLayout();
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(304, 268);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 29);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnSecretaries
            // 
            btnSecretaries.Location = new Point(206, 156);
            btnSecretaries.Name = "btnSecretaries";
            btnSecretaries.Size = new Size(94, 29);
            btnSecretaries.TabIndex = 1;
            btnSecretaries.Text = "Secretaries";
            btnSecretaries.UseVisualStyleBackColor = true;
            btnSecretaries.Click += btnSecretaries_Click;
            // 
            // btnTrainers
            // 
            btnTrainers.Location = new Point(358, 156);
            btnTrainers.Name = "btnTrainers";
            btnTrainers.Size = new Size(94, 29);
            btnTrainers.TabIndex = 2;
            btnTrainers.Text = "Trainers";
            btnTrainers.UseVisualStyleBackColor = true;
            btnTrainers.Click += btnTrainers_Click;
            // 
            // btnCourses
            // 
            btnCourses.Location = new Point(505, 156);
            btnCourses.Name = "btnCourses";
            btnCourses.Size = new Size(92, 35);
            btnCourses.TabIndex = 3;
            btnCourses.Text = "Courses";
            btnCourses.UseVisualStyleBackColor = true;
            btnCourses.Click += btnCourses_Click;
            // 
            // btnReports
            // 
            btnReports.Location = new Point(633, 162);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(94, 29);
            btnReports.TabIndex = 4;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnReports);
            Controls.Add(btnCourses);
            Controls.Add(btnTrainers);
            Controls.Add(btnSecretaries);
            Controls.Add(btnLogout);
            Name = "AdminForm";
            Text = "Admin";
            Load += AdminForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnLogout;
        private Button btnSecretaries;
        private Button btnTrainers;
        private Button btnCourses;
        private Button btnReports;
    }
}