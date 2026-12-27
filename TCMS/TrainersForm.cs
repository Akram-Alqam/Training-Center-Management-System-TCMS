using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net;
using System.Text;
using System.Windows.Forms;
using TCMS.Data;
using TCMS.Models;

namespace TCMS
{
    public partial class TrainersForm : Form
    {
        int selectedId = 0;
        public TrainersForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("Please fill in Name field.");
                return;
            }
            else if (txtAddress.Text == "")
            {
                MessageBox.Show("Please fill in Address field.");
                return;
            }
            else if (txtSalary.Text == "")
            {
                MessageBox.Show("Please fill in Salary field.");
                return;
            }
            decimal salary;
            try
            {
                salary = decimal.Parse(txtSalary.Text);
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please enter a valid salary.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            Trainer trainer = new Trainer()
            {
                Name = txtName.Text,
                Address = txtAddress.Text,
                Salary = salary
            };
            tcmsContext.Trainers.Add(trainer);
            tcmsContext.SaveChanges();
            MessageBox.Show("Trainer added successfully.");
            dgvTrainers.DataSource = tcmsContext.Trainers.ToList();
            txtName.Text = "";
            txtAddress.Text = "";
            txtSalary.Text = "";
        }

        private void TrainersForm_Load(object sender, EventArgs e)
        {
            TcmsContext tcmscontext = new TcmsContext();
            dgvTrainers.DataSource = tcmscontext.Trainers.ToList();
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
            bool found = tcmsContext.Trainers.Any(t => t.Id == id);
            if (found)
            {
                Trainer trainer = tcmsContext.Trainers.Where(t => t.Id == id).Single();
                selectedId = trainer.Id;
                txtName.Text = trainer.Name;
                txtAddress.Text = trainer.Address;
                txtSalary.Text = trainer.Salary.ToString();
            }
            else
            {
                selectedId = 0;
                MessageBox.Show("Trainer not found.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a trainer to update.");
                return;
            }
            if (txtName.Text == "")
            {
                MessageBox.Show("Please fill in Name field.");
                return;
            }
            else if (txtAddress.Text == "")
            {
                MessageBox.Show("Please fill in Address field.");
                return;
            }
            else if (txtSalary.Text == "")
            {
                MessageBox.Show("Please fill in Salary field.");
                return;
            }
            decimal salary;
            try
            {
                salary = decimal.Parse(txtSalary.Text);
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please enter a valid salary.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            Trainer trainer = tcmsContext.Trainers.Where(t => t.Id == selectedId).Single();
            trainer.Name = txtName.Text;
            trainer.Address = txtAddress.Text;
            trainer.Salary = salary;
            tcmsContext.SaveChanges();
            MessageBox.Show("Trainer updated successfully.");
            dgvTrainers.DataSource = tcmsContext.Trainers.ToList();
            txtName.Text = "";
            txtAddress.Text = "";
            txtSalary.Text = "";
            selectedId = 0;
            txtId.Text = "";
        }

        private void btnSearchName_Click(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            var result = tcmsContext.Trainers.Where(t => t.Name.Contains(txtSearchName.Text)).ToList();
            if (result.Count() == 0)
            {
                MessageBox.Show("No trainers found with the specified name.");
                return;
            }
            dgvTrainers.DataSource = result;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a trainer to delete.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            Trainer trainer = tcmsContext.Trainers.Where(t => t.Id == selectedId).Single();
            tcmsContext.Entry(trainer).Collection(t => t.Courses).Load();
            if (trainer.Courses.Count() > 0)
            {
                MessageBox.Show("Cannot delete trainer with assigned courses.");
                return;
            }
            tcmsContext.Trainers.Remove(trainer);
            tcmsContext.SaveChanges();
            dgvTrainers.DataSource = tcmsContext.Trainers.ToList();
            txtName.Text = "";
            txtAddress.Text = "";
            txtSalary.Text = "";
            txtId.Text = "";
            MessageBox.Show("Trainer deleted successfully.");
            selectedId = 0;
        }

        private void btnShowCourses_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a trainer first.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            Trainer trainer = tcmsContext.Trainers.Where(t => t.Id == selectedId).Single();
            tcmsContext.Entry(trainer).Collection(t => t.Courses).Load();
            dgvCourses.DataSource = trainer.Courses.Select(c => new { c.Title, c.Description, c.Fee }).ToList();

        }

        private void lblId_Click(object sender, EventArgs e)
        {

        }
    }
}
