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
    public partial class AllocationForm : Form
    {
        public AllocationForm()
        {
            InitializeComponent();
        }
        private void AllocationForm_Load(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            cmbCourse.DataSource = tcmsContext.Courses.Select(c => c.Title).ToList();
        }

        private void btnUnassigned_Click(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            var trainees = tcmsContext.Registrations.Where(r => r.Course.Title == cmbCourse.Text && !r.Trainee.TrainingGroups
            .Any(g => g.CourseId == r.CourseId)).Select(r => new
            {
                r.TraineeId,
                Trainee = r.Trainee.Name
            }).ToList();
            dgvAllocation.DataSource = trainees;
            if (trainees.Count() == 0)
            {
                MessageBox.Show("No unassigned trainees.");
            }
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            int traineeId;
            int groupId;
            try
            {
                traineeId = int.Parse(txtTraineeId.Text);
                groupId = int.Parse(txtGroupId.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid Ids.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            if (!tcmsContext.TrainingGroups.Any(g => g.TrainingGroupId == groupId))
            {
                MessageBox.Show("Group not found.");
                return;
            }
            TrainingGroup trainingGroup = tcmsContext.TrainingGroups.Include(g => g.Trainees).Where(g => g.TrainingGroupId == groupId).Single();
            if (!tcmsContext.Registrations.Any(r => r.TraineeId == traineeId && r.CourseId == trainingGroup.CourseId))
            {
                MessageBox.Show("Trainee is not registered in this group's course.");
                return;
            }
            if (tcmsContext.TrainingGroups.Any(g => g.CourseId == trainingGroup.CourseId && g.Trainees.Any(t => t.Id == traineeId)))
            {
                MessageBox.Show("Trainee is already in a group of this course.");
                return;
            }
            Trainee trainee = tcmsContext.Trainees.Where(t => t.Id == traineeId).Single();
            trainingGroup.Trainees.Add(trainee);
            tcmsContext.SaveChanges();
            MessageBox.Show("Trainee assigned successfully.");
            txtTraineeId.Text = "";
            txtGroupId.Text = "";
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int traineeId;
            int groupId;
            try
            {
                traineeId = int.Parse(txtTraineeId.Text);
                groupId = int.Parse(txtGroupId.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid Ids.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            if (!tcmsContext.TrainingGroups.Any(g => g.TrainingGroupId == groupId && g.Trainees.Any(t => t.Id == traineeId)))
            {
                MessageBox.Show("Trainee is not in this group.");
                return;
            }
            TrainingGroup trainingGroup = tcmsContext.TrainingGroups.Include(g => g.Trainees).Where(g => g.TrainingGroupId == groupId).Single();
            Trainee trainee = trainingGroup.Trainees.Where(t => t.Id == traineeId).Single();
            trainingGroup.Trainees.Remove(trainee);
            tcmsContext.SaveChanges();
            MessageBox.Show("Trainee removed from group.");
            txtTraineeId.Text = "";
            txtGroupId.Text = "";
        }

        private void btnGroupTrainees_Click(object sender, EventArgs e)
        {
            int groupId;
            try
            {
                groupId = int.Parse(txtGroupId.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid Group Id.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            var trainees = tcmsContext.Trainees.Where(t => t.TrainingGroups.Any(g => g.TrainingGroupId == groupId)).Select(t => new
            {
                t.Id,
                t.Name,
                t.Phone
            }).ToList();
            dgvAllocation.DataSource = trainees;
            if (trainees.Count() == 0)
            {
                MessageBox.Show("No trainees in this group.");
            }
        }

        private void btnTraineeGroups_Click(object sender, EventArgs e)
        {
            int traineeId;
            try {
                traineeId = int.Parse(txtTraineeId.Text);
            }
            catch (FormatException) {
                MessageBox.Show("Please enter a valid Trainee Id.");
                return;
            }
            TcmsContext tcmsContext = new TcmsContext();
            var groups = tcmsContext.TrainingGroups.Where(g => g.Trainees.Any(t => t.Id == traineeId)).Select(g => new{
                    Course = g.Course.Title,
                    g.Time,
                    g.Room
                }).ToList();
            dgvAllocation.DataSource = groups;
            if (groups.Count() == 0) {
                MessageBox.Show("This trainee has no groups.");
            }
        }
    }
}
