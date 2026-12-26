using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using TCMS.Data;
using TCMS.Models;

namespace TCMS
{
    public partial class TrainingGroupsForm : Form
    {
        int selectedId = 0;
        public TrainingGroupsForm()
        {
            InitializeComponent();
        }
        private void ShowGroups()
        {
            TcmsContext tcmsContext = new TcmsContext();
            dgvGroups.DataSource = tcmsContext.TrainingGroups.Select(g => new
            {
                g.TrainingGroupId,
                Course = g.Course.Title,
                g.Time,
                g.Room
            }).ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbCourse.Text == "")
            {
                MessageBox.Show("Please fill the Course field.");
                return;
            }
            else if (txtTime.Text == "")
            {
                MessageBox.Show("Please fill the Time field.");
                return;
            }
            else if (txtRoom.Text == "")
            {
                MessageBox.Show("Please fill the Room field.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            Course course = tcmsContext.Courses.Where(c => c.Title == cmbCourse.Text).First();
            TrainingGroup trainingGroup = new TrainingGroup()
            {
                Time = txtTime.Text,
                Room = txtRoom.Text,
                CourseId = course.CourseId
            };
            tcmsContext.TrainingGroups.Add(trainingGroup);
            tcmsContext.SaveChanges();
            MessageBox.Show("Group added successfully");
            ShowGroups();
            txtTime.Text = "";
            txtRoom.Text = "";
        }

        private void TrainingGroupsForm_Load(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            cmbCourse.DataSource = tcmsContext.Courses.Select(c => c.Title).ToList();
            ShowGroups();
        }

        private void dgvGroups_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            int id;
            try
            {
                id = int.Parse(txtGroupId.Text);
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Please enter a valid Id.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            bool found = tcmsContext.TrainingGroups.Any(t => t.TrainingGroupId == id);
            if (found)
            {
                TrainingGroup trainingGroup = tcmsContext.TrainingGroups.Where(t => t.TrainingGroupId == id).Single();
                selectedId = trainingGroup.TrainingGroupId;
                txtTime.Text = trainingGroup.Time;
                txtRoom.Text = trainingGroup.Room;
            }
            else
            {
                selectedId = 0;
                MessageBox.Show("Training Group not found.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please search for a Training Group first.");
                return;
            }
            if (txtGroupId.Text == "")
            {
                MessageBox.Show("Please fill the Group Id fields.");
                return;
            }
            else if (txtTime.Text == "")
            {
                MessageBox.Show("Please fill the Time fields.");
                return;
            }
            else if (txtRoom.Text == "")
            {
                MessageBox.Show("Please fill the Room fields.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            TrainingGroup trainingGroup = tcmsContext.TrainingGroups.Where(t => t.TrainingGroupId == selectedId).Single();
            trainingGroup.Time = txtTime.Text;
            trainingGroup.Room = txtRoom.Text;
            tcmsContext.SaveChanges();
            MessageBox.Show("Training Group updated successfully.");
            ShowGroups();
            txtGroupId.Text = "";
            txtTime.Text = "";
            txtRoom.Text = "";
            selectedId = 0;
        }

        private void btnCourseGroups_Click(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            var groups = tcmsContext.TrainingGroups.Where(g => g.Course.Title == cmbCourse.Text).Select(g => new {
                    g.TrainingGroupId,
                    Course = g.Course.Title,
                    g.Time,
                    g.Room
                }).ToList();
            dgvGroups.DataSource = groups;
            if (groups.Count() == 0) {
                MessageBox.Show("No groups for this course.");
                return;
            }
        }
    }
}
