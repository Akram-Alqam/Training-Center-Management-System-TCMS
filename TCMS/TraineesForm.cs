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
    public partial class TraineesForm : Form
    {
        int selectedId = 0;
        public TraineesForm()
        {
            InitializeComponent();
        }

        private void TraineesForm_Load(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            dgvTrainees.DataSource = tcmsContext.Trainees.ToList();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("Please fill in the Name field.");
                return;
            }
            else if (txtAddress.Text == "")
            {
                MessageBox.Show("Please fill in the Address field.");
                return;
            }
            else if (txtPhone.Text == "")
            {
                MessageBox.Show("Please fill in the Phone field.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            Trainee trainee = new Trainee()
            {
                Name = txtName.Text,
                Address = txtAddress.Text,
                Phone = txtPhone.Text
            };
            tcmsContext.Trainees.Add(trainee);
            tcmsContext.SaveChanges();
            MessageBox.Show("Trainee added successfully.");
            dgvTrainees.DataSource = tcmsContext.Trainees.ToList();
            txtName.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
        }

        private void label1_Click(object sender, EventArgs e)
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
            bool found = tcmsContext.Trainees.Any(t => t.Id == id);
            if (found)
            {
                Trainee trainee = tcmsContext.Trainees.Where(t => t.Id == id).Single();
                selectedId = trainee.Id;
                txtName.Text = trainee.Name;
                txtAddress.Text = trainee.Address;
                txtPhone.Text = trainee.Phone;
            }
            else
            {
                selectedId = 0;
                MessageBox.Show("Trainee not found.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please search for a Trainee first.");
                return;
            }
            if (txtName.Text == "")
            {
                MessageBox.Show("Please fill the Name fields.");
                return;
            }
            else if (txtAddress.Text == "")
            {
                MessageBox.Show("Please fill the Address fields.");
                return;
            }
            else if (txtPhone.Text == "")
            {
                MessageBox.Show("Please fill the Phone fields.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            Trainee trainee = tcmsContext.Trainees.Where(t => t.Id == selectedId).Single();
            trainee.Name = txtName.Text;
            trainee.Address = txtAddress.Text;
            trainee.Phone = txtPhone.Text;
            tcmsContext.SaveChanges();
            MessageBox.Show("Trainee updated successfully.");
            dgvTrainees.DataSource = tcmsContext.Trainees.ToList();
            txtName.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
            txtId.Text = "";
            selectedId = 0;
        }

        private void btnSearchName_Click(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            var result = tcmsContext.Trainees.Where(t => t.Name.Contains(txtSearchName.Text)).ToList();
            if (result.Count() == 0)
            {
                MessageBox.Show("No trainees found with the specified name.");
                return;
            }
            dgvTrainees.DataSource = result;
        }

        private void btnShowCourses_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) {
                MessageBox.Show("Please load a trainee first.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            Trainee trainee = tcmsContext.Trainees.Include(t => t.Registrations).ThenInclude(r => r.Course).Where(t => t.Id == selectedId).Single();
            dgvTraineeCourses.DataSource = trainee.Registrations.Select(r => new{
                Title = r.Course.Title,
                RegistrationDate = r.RegistrationDate
            }).ToList();

        }
    }
}
