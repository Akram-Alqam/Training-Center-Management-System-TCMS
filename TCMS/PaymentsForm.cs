using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TCMS.Data;
using TCMS.Models;

namespace TCMS
{
    public partial class PaymentsForm : Form
    {
        public PaymentsForm()
        {
            InitializeComponent();
        }

        private void ShowBalance(int traineeId)
        {
            TcmsContext tcmsContext = new TcmsContext();
            Course course = tcmsContext.Courses.Where(c => c.Title == cmbCourse.Text).First();
            decimal paid = tcmsContext.Payments.Where(p => p.Registration.TraineeId == traineeId && p.Registration.CourseId == course.CourseId).Sum(p => p.Amount);
            decimal remaining = course.Fee - paid;
            lblFee.Text = "Fee: " + course.Fee;
            lblPaid.Text = "Paid: " + paid;
            lblRemaining.Text = "Remaining: " + remaining;
        }

        private void PaymentsForm_Load(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            cmbCourse.DataSource = tcmsContext.Courses.Select(c => c.Title).ToList();
        }

        private void btnAddPayment_Click(object sender, EventArgs e)
        {
            int traineeId;
            try
            {
                traineeId = int.Parse(txtTraineeId.Text);
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please enter a valid Id.");
                return;
            }
            decimal amount;
            try
            {
                amount = decimal.Parse(txtAmount.Text);
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please enter a valid Amount.");
                return;
            }
            if (amount <= 0)
            {
                MessageBox.Show("Amount must be greater than 0.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            if (!tcmsContext.Registrations.Any(r => r.TraineeId == traineeId && r.Course.Title == cmbCourse.Text))
            {
                MessageBox.Show("Trainee is not registered in this course.");
                return;
            }
            Registration registration = tcmsContext.Registrations.Where(r => r.TraineeId == traineeId && r.Course.Title == cmbCourse.Text).First();
            
            decimal paid = tcmsContext.Payments.Where(p => p.RegistrationId == registration.RegistrationId).Sum(p => p.Amount);
            Course course = tcmsContext.Courses.Where(c => c.CourseId == registration.CourseId).First();
            decimal remaining = course.Fee - paid;
            if (amount > remaining) {
                MessageBox.Show("Amount is more than the remaining balance: " + remaining);
                return;
            }

            Payment payment = new Payment()
            {
                RegistrationId = registration.RegistrationId,
                PaymentDate = System.DateTime.Now,
                Amount = amount
            };
            tcmsContext.Payments.Add(payment);
            tcmsContext.SaveChanges();
            MessageBox.Show("Payment added successfully.");
            dgvPayments.DataSource = tcmsContext.Payments.Select(p => new
            {
                Trainee = p.Registration.Trainee.Name,
                Course = p.Registration.Course.Title,
                p.Amount,
                p.PaymentDate
            }).ToList();
            ShowBalance(traineeId);
            txtAmount.Text = "";
        }

        private void btnShowPayments_Click(object sender, EventArgs e)
        {
            int traineeId;
            try{
                traineeId = int.Parse(txtTraineeId.Text);
            }
            catch (FormatException ex) {
                MessageBox.Show("Please enter a valid Trainee Id.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            var payments = tcmsContext.Payments.Where(p => p.Registration.TraineeId == traineeId && p.Registration.Course.Title == cmbCourse.Text).Select(p => new {
                    Trainee = p.Registration.Trainee.Name,
                    Course = p.Registration.Course.Title,
                    p.Amount,
                    p.PaymentDate
                }).ToList();
            dgvPayments.DataSource = payments;
            ShowBalance(traineeId);
            if (payments.Count() == 0) {
                MessageBox.Show("No payments found.");
            }
        }
    }
}
