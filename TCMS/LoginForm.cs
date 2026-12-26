using TCMS.Data;
using TCMS.Models;

namespace TCMS
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "Akram" && txtPassword.Text == "Akram123") {
                AdminForm adminForm = new AdminForm();
                this.Hide();
                adminForm.ShowDialog();
                txtPassword.Text = "";
                this.Show();
            }
            else {
                TcmsContext tcmsContext = new TcmsContext();
                bool found = tcmsContext.Secretaries.Any(s => s.Username == txtUsername.Text && s.Password == txtPassword.Text);
                if (found) {
                    SecretaryForm secretaryForm = new SecretaryForm();
                    this.Hide();
                    secretaryForm.ShowDialog();
                    txtPassword.Text = "";
                    this.Show();
                }
                else {
                    MessageBox.Show("Wrong username or password");
                }
            }
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
