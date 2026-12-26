using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TCMS.Data;
using TCMS.Models;
using Microsoft.EntityFrameworkCore;

namespace TCMS
{
    public partial class CoursesForm : Form
    {
        int selectedId = 0;
        List<Trainer> trainers;
        private void ShowCourses()
        {
            TcmsContext tcmsContext = new TcmsContext();
            var courses = tcmsContext.Courses.Include(c => c.Trainer).ToList();
            dgvCourses.DataSource = courses.Select(c => new
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description,
                Fee = c.Fee,
                Trainer = c.Trainer.Name
            }).ToList();
        }
        public CoursesForm()
        {
            InitializeComponent();
        }

        private void CoursesForm_Load(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            trainers = tcmsContext.Trainers.ToList();
            cmbTrainer.DataSource = trainers;
            ShowCourses();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbTrainer.SelectedItem == null)
            {
                MessageBox.Show("Please select a trainer.");
                return;
            }
            if (txtTitle.Text == "")
            {
                MessageBox.Show("Please fill in the Title field.");
                return;
            }
            else if (txtDescription.Text == "")
            {
                MessageBox.Show("Please fill in the Description field.");
                return;
            }
            else if (txtFee.Text == "")
            {
                MessageBox.Show("Please fill in the Fee field.");
                return;
            }
            decimal price;
            try
            {
                price = decimal.Parse(txtFee.Text);
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please enter a valid Fee.");
                return;
            }
            Trainer trainer = (Trainer)cmbTrainer.SelectedItem;
            TcmsContext tcmsContext = new TcmsContext();
            Course course = new Course()
            {
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                Fee = price,
                TrainerId = trainer.Id
            };
            tcmsContext.Courses.Add(course);
            tcmsContext.SaveChanges();
            MessageBox.Show("Course added successfully.");
            ShowCourses();
            txtTitle.Text = "";
            txtDescription.Text = "";
            txtFee.Text = "";

        }

        private void cmbTrainer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblTrainer_Click(object sender, EventArgs e)
        {

        }

        private void dgvCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            try
            {
                id = int.Parse(txtId.Text);
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please enter a valid Id.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            bool found = tcmsContext.Courses.Any(c => c.CourseId == id);
            if (found)
            {
                Course course = tcmsContext.Courses.Where(c => c.CourseId == id).Single();
                selectedId = course.CourseId;
                txtTitle.Text = course.Title;
                txtDescription.Text = course.Description;
                txtFee.Text = course.Fee.ToString();
                cmbTrainer.SelectedItem = trainers.Where(t => t.Id == course.TrainerId).Single();
            }
            else
            {
                selectedId = 0;
                MessageBox.Show("Course not found");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a course to update.");
                return;
            }
            if (cmbTrainer.SelectedItem == null)
            {
                MessageBox.Show("Please select a trainer.");
                return;
            }
            if (txtTitle.Text == "")
            {
                MessageBox.Show("Please fill in the Title field.");
                return;
            }
            else if (txtDescription.Text == "")
            {
                MessageBox.Show("Please fill in the Description field.");
                return;
            }
            else if (txtFee.Text == "")
            {
                MessageBox.Show("Please fill in the Fee field.");
                return;
            }
            decimal fee;
            try
            {
                fee = decimal.Parse(txtFee.Text);
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please enter a valid Fee.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            Course course = tcmsContext.Courses.Where(c => c.CourseId == selectedId).Single();
            course.Title = txtTitle.Text;
            course.Description = txtDescription.Text;
            course.Fee = fee;
            Trainer trainer = (Trainer)cmbTrainer.SelectedItem;
            course.TrainerId = trainer.Id;
            tcmsContext.SaveChanges();
            MessageBox.Show("Course updated successfully.");
            ShowCourses();
            txtTitle.Text = "";
            txtDescription.Text = "";
            txtFee.Text = "";
            txtId.Text = "";
            selectedId = 0;
        }

        private void btnSearchTitle_Click(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            var result = tcmsContext.Courses.Include(c => c.Trainer).Where(c => c.Title.Contains(txtSearchTitle.Text)).ToList();
            if (result.Count() == 0)
            {
                MessageBox.Show("No courses found with the specifed title.");
                return;
            }
            dgvCourses.DataSource = result.Select(c => new
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description,
                Fee = c.Fee,
                Trainer = c.Trainer.Name
            }).ToList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Enter the Course Id and click Load by Id first.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            Course course = tcmsContext.Courses.Where(c => c.CourseId == selectedId).Single();
            tcmsContext.Entry(course).Collection(c => c.Registrations).Load();
            tcmsContext.Entry(course).Collection(c => c.TrainingGroups).Load();
            if (course.Registrations.Count() > 0 || course.TrainingGroups.Count() > 0)
            {
                MessageBox.Show("Cannot delete this course, it has registrations or training groups.");
                return;
            }
            tcmsContext.Courses.Remove(course);
            tcmsContext.SaveChanges();
            MessageBox.Show("Course deleted successfully.");
            ShowCourses();
            txtTitle.Text = "";
            txtDescription.Text = "";
            txtFee.Text = "";
            txtId.Text = "";
            selectedId = 0;
        }

        private void txtFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
