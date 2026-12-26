namespace TCMS
{
    partial class PaymentsForm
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
            cmbCourse = new ComboBox();
            txtAmount = new TextBox();
            btnAddPayment = new Button();
            dgvPayments = new DataGridView();
            lblTraineeId = new Label();
            lblAmount = new Label();
            btnShowPayments = new Button();
            lblFee = new Label();
            lblPaid = new Label();
            lblRemaining = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            SuspendLayout();
            // 
            // txtTraineeId
            // 
            txtTraineeId.Location = new Point(726, 69);
            txtTraineeId.Name = "txtTraineeId";
            txtTraineeId.Size = new Size(200, 27);
            txtTraineeId.TabIndex = 0;
            // 
            // cmbCourse
            // 
            cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(723, 125);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(200, 28);
            cmbCourse.TabIndex = 1;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(723, 182);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(203, 27);
            txtAmount.TabIndex = 2;
            // 
            // btnAddPayment
            // 
            btnAddPayment.Location = new Point(770, 255);
            btnAddPayment.Name = "btnAddPayment";
            btnAddPayment.Size = new Size(94, 29);
            btnAddPayment.TabIndex = 3;
            btnAddPayment.Text = "Add";
            btnAddPayment.UseVisualStyleBackColor = true;
            btnAddPayment.Click += btnAddPayment_Click;
            // 
            // dgvPayments
            // 
            dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPayments.Location = new Point(12, 34);
            dgvPayments.Name = "dgvPayments";
            dgvPayments.RowHeadersWidth = 51;
            dgvPayments.Size = new Size(679, 473);
            dgvPayments.TabIndex = 4;
            // 
            // lblTraineeId
            // 
            lblTraineeId.AutoSize = true;
            lblTraineeId.Location = new Point(953, 76);
            lblTraineeId.Name = "lblTraineeId";
            lblTraineeId.Size = new Size(74, 20);
            lblTraineeId.TabIndex = 5;
            lblTraineeId.Text = "Trainee Id";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(962, 189);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(62, 20);
            lblAmount.TabIndex = 6;
            lblAmount.Text = "Amount";
            // 
            // btnShowPayments
            // 
            btnShowPayments.Location = new Point(770, 301);
            btnShowPayments.Name = "btnShowPayments";
            btnShowPayments.Size = new Size(141, 37);
            btnShowPayments.TabIndex = 7;
            btnShowPayments.Text = "Show payments";
            btnShowPayments.UseVisualStyleBackColor = true;
            btnShowPayments.Click += btnShowPayments_Click;
            // 
            // lblFee
            // 
            lblFee.AutoSize = true;
            lblFee.Location = new Point(770, 353);
            lblFee.Name = "lblFee";
            lblFee.Size = new Size(35, 20);
            lblFee.TabIndex = 8;
            lblFee.Text = "Fee:";
            // 
            // lblPaid
            // 
            lblPaid.AutoSize = true;
            lblPaid.Location = new Point(770, 396);
            lblPaid.Name = "lblPaid";
            lblPaid.Size = new Size(40, 20);
            lblPaid.TabIndex = 9;
            lblPaid.Text = "Paid:";
            // 
            // lblRemaining
            // 
            lblRemaining.AutoSize = true;
            lblRemaining.Location = new Point(770, 443);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(83, 20);
            lblRemaining.TabIndex = 10;
            lblRemaining.Text = "Remaining:";
            // 
            // PaymentsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1049, 538);
            Controls.Add(lblRemaining);
            Controls.Add(lblPaid);
            Controls.Add(lblFee);
            Controls.Add(btnShowPayments);
            Controls.Add(lblAmount);
            Controls.Add(lblTraineeId);
            Controls.Add(dgvPayments);
            Controls.Add(btnAddPayment);
            Controls.Add(txtAmount);
            Controls.Add(cmbCourse);
            Controls.Add(txtTraineeId);
            Name = "PaymentsForm";
            Text = "PaymentsForm";
            Load += PaymentsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTraineeId;
        private ComboBox cmbCourse;
        private TextBox txtAmount;
        private Button btnAddPayment;
        private DataGridView dgvPayments;
        private Label lblTraineeId;
        private Label lblAmount;
        private Button btnShowPayments;
        private Label lblFee;
        private Label lblPaid;
        private Label lblRemaining;
    }
}