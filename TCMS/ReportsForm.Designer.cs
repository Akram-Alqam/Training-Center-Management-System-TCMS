namespace TCMS
{
    partial class ReportsForm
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
            btnTraineesCount = new Button();
            dgvReport = new DataGridView();
            btnPaymentsTotal = new Button();
            btnTopCourse = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // btnTraineesCount
            // 
            btnTraineesCount.Location = new Point(666, 96);
            btnTraineesCount.Name = "btnTraineesCount";
            btnTraineesCount.Size = new Size(196, 39);
            btnTraineesCount.TabIndex = 0;
            btnTraineesCount.Text = "Trainees per course";
            btnTraineesCount.UseVisualStyleBackColor = true;
            btnTraineesCount.Click += btnTraineesCount_Click;
            // 
            // dgvReport
            // 
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Location = new Point(12, 12);
            dgvReport.Name = "dgvReport";
            dgvReport.RowHeadersWidth = 51;
            dgvReport.Size = new Size(628, 498);
            dgvReport.TabIndex = 1;
            dgvReport.CellContentClick += dgvReport_CellContentClick;
            // 
            // btnPaymentsTotal
            // 
            btnPaymentsTotal.Location = new Point(666, 163);
            btnPaymentsTotal.Name = "btnPaymentsTotal";
            btnPaymentsTotal.Size = new Size(196, 39);
            btnPaymentsTotal.TabIndex = 2;
            btnPaymentsTotal.Text = "Payments per course";
            btnPaymentsTotal.UseVisualStyleBackColor = true;
            btnPaymentsTotal.Click += btnPaymentsTotal_Click;
            // 
            // btnTopCourse
            // 
            btnTopCourse.Location = new Point(666, 226);
            btnTopCourse.Name = "btnTopCourse";
            btnTopCourse.Size = new Size(196, 39);
            btnTopCourse.TabIndex = 3;
            btnTopCourse.Text = "Most registered course";
            btnTopCourse.UseVisualStyleBackColor = true;
            btnTopCourse.Click += btnTopCourse_Click;
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(970, 522);
            Controls.Add(btnTopCourse);
            Controls.Add(btnPaymentsTotal);
            Controls.Add(dgvReport);
            Controls.Add(btnTraineesCount);
            Name = "ReportsForm";
            Text = "Reports";
            Load += ReportsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnTraineesCount;
        private DataGridView dgvReport;
        private Button btnPaymentsTotal;
        private Button btnTopCourse;
    }
}