namespace TCMS
{
    partial class SecretaryForm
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
            btnTrainees = new Button();
            btnGroups = new Button();
            btnRegistrations = new Button();
            btnAllocation = new Button();
            btnPayments = new Button();
            SuspendLayout();
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.LightGray;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.Black;
            btnLogout.Location = new Point(283, 335);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(171, 29);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnTrainees
            // 
            btnTrainees.BackColor = Color.LightGray;
            btnTrainees.FlatStyle = FlatStyle.Flat;
            btnTrainees.Font = new Font("Segoe UI", 10.8F);
            btnTrainees.ForeColor = Color.Black;
            btnTrainees.Location = new Point(283, 38);
            btnTrainees.Name = "btnTrainees";
            btnTrainees.Size = new Size(171, 36);
            btnTrainees.TabIndex = 1;
            btnTrainees.Text = "Trainees";
            btnTrainees.UseVisualStyleBackColor = false;
            btnTrainees.Click += btnTrainees_Click;
            // 
            // btnGroups
            // 
            btnGroups.BackColor = Color.LightGray;
            btnGroups.FlatStyle = FlatStyle.Flat;
            btnGroups.Font = new Font("Segoe UI", 10.8F);
            btnGroups.ForeColor = Color.Black;
            btnGroups.Location = new Point(283, 105);
            btnGroups.Name = "btnGroups";
            btnGroups.Size = new Size(171, 36);
            btnGroups.TabIndex = 2;
            btnGroups.Text = "Training groups";
            btnGroups.UseVisualStyleBackColor = false;
            btnGroups.Click += btnGroups_Click;
            // 
            // btnRegistrations
            // 
            btnRegistrations.BackColor = Color.LightGray;
            btnRegistrations.FlatStyle = FlatStyle.Flat;
            btnRegistrations.Font = new Font("Segoe UI", 10.8F);
            btnRegistrations.ForeColor = Color.Black;
            btnRegistrations.Location = new Point(283, 157);
            btnRegistrations.Name = "btnRegistrations";
            btnRegistrations.Size = new Size(171, 36);
            btnRegistrations.TabIndex = 3;
            btnRegistrations.Text = "Registrations";
            btnRegistrations.UseVisualStyleBackColor = false;
            btnRegistrations.Click += btnRegistrations_Click;
            // 
            // btnAllocation
            // 
            btnAllocation.BackColor = Color.LightGray;
            btnAllocation.FlatStyle = FlatStyle.Flat;
            btnAllocation.Font = new Font("Segoe UI", 10.8F);
            btnAllocation.ForeColor = Color.Black;
            btnAllocation.Location = new Point(283, 214);
            btnAllocation.Name = "btnAllocation";
            btnAllocation.Size = new Size(171, 36);
            btnAllocation.TabIndex = 4;
            btnAllocation.Text = "Allocation";
            btnAllocation.UseVisualStyleBackColor = false;
            btnAllocation.Click += btnAllocation_Click;
            // 
            // btnPayments
            // 
            btnPayments.BackColor = Color.LightGray;
            btnPayments.FlatStyle = FlatStyle.Flat;
            btnPayments.Font = new Font("Segoe UI", 10.8F);
            btnPayments.ForeColor = Color.Black;
            btnPayments.Location = new Point(283, 258);
            btnPayments.Name = "btnPayments";
            btnPayments.Size = new Size(171, 36);
            btnPayments.TabIndex = 5;
            btnPayments.Text = "Payments";
            btnPayments.UseVisualStyleBackColor = false;
            btnPayments.Click += btnPayments_Click;
            // 
            // SecretaryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnPayments);
            Controls.Add(btnAllocation);
            Controls.Add(btnRegistrations);
            Controls.Add(btnGroups);
            Controls.Add(btnTrainees);
            Controls.Add(btnLogout);
            Name = "SecretaryForm";
            Text = "Secretary";
            Load += SecretaryForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnLogout;
        private Button btnTrainees;
        private Button btnGroups;
        private Button btnRegistrations;
        private Button btnAllocation;
        private Button btnPayments;
    }
}