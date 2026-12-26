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
    public partial class RegistrationsForm : Form
    {
        public RegistrationsForm()
        {
            InitializeComponent();
        }

        private void ShowRegistrations()
        {
            TcmsContext tcmsContext = new TcmsContext();
            dgvRegistrations.DataSource = tcmsContext.Registrations.Select(r => new
            {
                Trainee = r.Trainee.Name,
                Course = r.Course.Title,
                r.RegistrationDate
            }).ToList();
        }

        private void RegistrationsForm_Load(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            cmbCourse.DataSource = tcmsContext.Courses.Select(c => c.Title).ToList();
            ShowRegistrations();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            int id;
            try
            {
                id = int.Parse(txtTraineeId.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid Id.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            bool found = tcmsContext.Trainees.Any(t => t.Id == id);
            if (found == false)
            {
                MessageBox.Show("Trainee not found.");
                return;
            }
            Course course = tcmsContext.Courses.Where(c => c.Title == cmbCourse.Text).First();
            bool registered = tcmsContext.Registrations.Any(r => r.TraineeId == id && r.CourseId == course.CourseId);
            if (registered)
            {
                MessageBox.Show("Trainee is already registered in this course.");
                return;
            }
            Registration registration = new Registration()
            {
                TraineeId = id,
                CourseId = course.CourseId,
                RegistrationDate = System.DateTime.Now
            };
            tcmsContext.Registrations.Add(registration);
            tcmsContext.SaveChanges();
            MessageBox.Show("Trainee registered successfully.");
            ShowRegistrations();
            txtTraineeId.Text = "";
        }

        private void btnCourseTrainees_Click(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            var trainees = tcmsContext.Registrations.Where(r => r.Course.Title == cmbCourse.Text).Select(r => new {
                    Trainee = r.Trainee.Name,
                    Phone = r.Trainee.Phone,
                    r.RegistrationDate
                }).ToList();
            dgvRegistrations.DataSource = trainees;
            if (trainees.Count() == 0) { 
                MessageBox.Show("No trainees in this course.");
            }
        }
    }
}
