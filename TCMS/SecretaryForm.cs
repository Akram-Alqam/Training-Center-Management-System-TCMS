using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TCMS
{
    public partial class SecretaryForm : Form
    {
        public SecretaryForm()
        {
            InitializeComponent();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTrainees_Click(object sender, EventArgs e)
        {
            TraineesForm traineesForm = new TraineesForm();
            traineesForm.ShowDialog();
        }

        private void btnGroups_Click(object sender, EventArgs e)
        {
            TrainingGroupsForm trainingGroupsForm = new TrainingGroupsForm();
            trainingGroupsForm.ShowDialog();
        }

        private void btnRegistrations_Click(object sender, EventArgs e)
        {
            RegistrationsForm registrationsForm = new RegistrationsForm();
            registrationsForm.ShowDialog();
        }

        private void btnAllocation_Click(object sender, EventArgs e)
        {
            AllocationForm allocationForm = new AllocationForm();
            allocationForm.ShowDialog();
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            PaymentsForm paymentsForm = new PaymentsForm();
            paymentsForm.ShowDialog();
        }

        private void SecretaryForm_Load(object sender, EventArgs e)
        {

        }
    }
}
