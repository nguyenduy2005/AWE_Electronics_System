using System;
using System.Windows.Forms;
using AWE.BLL;

namespace AWE.StaffDesktop
{
    public partial class FormLogin : Form
    {
        private readonly UserBLL _userBll = new UserBLL();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            btnLogin.Enabled = false;

            try
            {
                string username = txtUsername.Text?.Trim() ?? string.Empty;
                string password = txtPassword.Text ?? string.Empty;

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    lblError.Text = "Username and password are required.";
                    return;
                }

                bool ok = _userBll.ValidateLogin(username, password);

                if (ok)
                {
                    UserSession.StartSession(username, username);

                    var mainForm = new Form1();
                    mainForm.CurrentUserName = UserSession.DisplayName;
                    Hide();
                    mainForm.ShowDialog();
                    Close();
                }
                else
                {
                    lblError.Text = "Invalid username or password.";
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = $"An error occurred: {ex.Message}";
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
