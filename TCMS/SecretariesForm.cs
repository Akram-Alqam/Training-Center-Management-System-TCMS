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
    public partial class SecretariesForm : Form
    {
        int selectedId = 0;
        public SecretariesForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("Please enter a name for the secretary.");
                return;
            }
            else if (txtAddress.Text == "")
            {
                MessageBox.Show("Please enter an address for the secretary.");
                return;
            }
            else if (txtUsername.Text == "")
            {
                MessageBox.Show("Please enter a username for the secretary.");
                return;
            }
            else if (txtPassword.Text == "")
            {
                MessageBox.Show("Please enter a password for the secretary.");
                return;
            }
            else
            {
                TcmsContext tcmsContext = new TcmsContext();
                bool exists = tcmsContext.Secretaries.Any(s => s.Username == txtUsername.Text);
                if (exists)
                {
                    MessageBox.Show("This username already exists.");
                    return;
                }
                Secretary secretary = new Secretary()
                {
                    Name = txtName.Text,
                    Address = txtAddress.Text,
                    Username = txtUsername.Text,
                    Password = txtPassword.Text
                };
                tcmsContext.Secretaries.Add(secretary);
                tcmsContext.SaveChanges();
                MessageBox.Show("Secretary added successfully.");
                dgvSecretaries.DataSource = tcmsContext.Secretaries.ToList();
                txtName.Text = "";
                txtAddress.Text = "";
                txtUsername.Text = "";
                txtPassword.Text = "";
            }
        }

        private void SecretariesForm_Load(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            dgvSecretaries.DataSource = tcmsContext.Secretaries.ToList();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please search for a secretary first.");
                return;
            }
            if (txtName.Text == "")
            {
                MessageBox.Show("Please enter a name for the secretary.");
                return;
            }
            else if (txtAddress.Text == "")
            {
                MessageBox.Show("Please fill the Address field.");
                return;
            }
            else if (txtUsername.Text == "")
            {
                MessageBox.Show("Please enter a username for the secretary.");
                return;
            }
            else if (txtPassword.Text == "")
            {
                MessageBox.Show("Please enter a password for the secretary.");
                return;
            }
            else {
                TcmsContext tcmsContext = new TcmsContext();
                bool exists = tcmsContext.Secretaries.Any(s => s.Username == txtUsername.Text && s.Id != selectedId);
                if (exists)
                {
                    MessageBox.Show("This username already exists.");
                    return;
                }
                Secretary secretary = tcmsContext.Secretaries.Where(s => s.Id == selectedId).Single();
                secretary.Name = txtName.Text;
                secretary.Address = txtAddress.Text;
                secretary.Username = txtUsername.Text;
                secretary.Password = txtPassword.Text;
                tcmsContext.SaveChanges();
                MessageBox.Show("Secretary updated successfully.");
                dgvSecretaries.DataSource = tcmsContext.Secretaries.ToList();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            TcmsContext tcmsContext = new TcmsContext();
            bool found = tcmsContext.Secretaries.Any(s => s.Username == txtUsername.Text);
            if (found) {
                Secretary secretary = tcmsContext.Secretaries.Where(s => s.Username == txtUsername.Text).Single();
                selectedId = secretary.Id;
                txtName.Text = secretary.Name;
                txtAddress.Text = secretary.Address;
                txtPassword.Text = secretary.Password;
            }
            else {
                selectedId = 0;
                MessageBox.Show("Secretary not found.");
            }
        }
    }
}
