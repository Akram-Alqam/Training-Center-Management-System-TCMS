using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TCMS
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSecretaries_Click(object sender, EventArgs e)
        {
            SecretariesForm secretariesForm = new SecretariesForm();
            secretariesForm.ShowDialog();
        }

        private void btnTrainers_Click(object sender, EventArgs e)
        {
            TrainersForm trainersform = new TrainersForm();
            trainersform.ShowDialog();
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            CoursesForm coursesForm = new CoursesForm();
            coursesForm.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.ShowDialog();
        }
    }
}
