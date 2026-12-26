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
            btnLogout.Location = new Point(80, 286);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(171, 29);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnTrainees
            // 
            btnTrainees.Location = new Point(80, 27);
            btnTrainees.Name = "btnTrainees";
            btnTrainees.Size = new Size(171, 36);
            btnTrainees.TabIndex = 1;
            btnTrainees.Text = "Trainees";
            btnTrainees.UseVisualStyleBackColor = true;
            btnTrainees.Click += btnTrainees_Click;
            // 
            // btnGroups
            // 
            btnGroups.Location = new Point(80, 93);
            btnGroups.Name = "btnGroups";
            btnGroups.Size = new Size(171, 32);
            btnGroups.TabIndex = 2;
            btnGroups.Text = "Training groups";
            btnGroups.UseVisualStyleBackColor = true;
            btnGroups.Click += btnGroups_Click;
            // 
            // btnRegistrations
            // 
            btnRegistrations.Location = new Point(80, 143);
            btnRegistrations.Name = "btnRegistrations";
            btnRegistrations.Size = new Size(159, 32);
            btnRegistrations.TabIndex = 3;
            btnRegistrations.Text = "Registrations";
            btnRegistrations.UseVisualStyleBackColor = true;
            btnRegistrations.Click += btnRegistrations_Click;
            // 
            // btnAllocation
            // 
            btnAllocation.Location = new Point(80, 190);
            btnAllocation.Name = "btnAllocation";
            btnAllocation.Size = new Size(159, 29);
            btnAllocation.TabIndex = 4;
            btnAllocation.Text = "Allocation";
            btnAllocation.UseVisualStyleBackColor = true;
            btnAllocation.Click += btnAllocation_Click;
            // 
            // btnPayments
            // 
            btnPayments.Location = new Point(80, 235);
            btnPayments.Name = "btnPayments";
            btnPayments.Size = new Size(159, 29);
            btnPayments.TabIndex = 5;
            btnPayments.Text = "Payments";
            btnPayments.UseVisualStyleBackColor = true;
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