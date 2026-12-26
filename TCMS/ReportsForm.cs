using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TCMS.Data;
using Microsoft.EntityFrameworkCore;

namespace TCMS
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {

        }

        private void dgvReport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnTraineesCount_Click(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            var courses = tcmsContext.Courses.Include(c => c.Registrations).ToList();
            dgvReport.DataSource = courses.Select(c => new
            {
                Title = c.Title,
                TraineesCount = c.Registrations.Count()
            }).ToList();

        }

        private void btnPaymentsTotal_Click(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            var courses = tcmsContext.Courses.Include(c => c.Registrations).ThenInclude(r => r.Payments).ToList();
            dgvReport.DataSource = courses.Select(c => new
            {
                Title = c.Title,
                TotalPayments = c.Registrations.Sum(r => r.Payments.Sum(p => p.Amount))
            }).ToList();
        }

        private void btnTopCourse_Click(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            var courses = tcmsContext.Courses.Include(c => c.Registrations).ToList();
            dgvReport.DataSource = courses.OrderByDescending(c => c.Registrations.Count()).Take(1).Select(c => new{
                    Title = c.Title,
                    TraineesCount = c.Registrations.Count()
                }).ToList();
        }
    }
}
