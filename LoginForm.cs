using System;
using System.Windows.Forms;

namespace StarBuko
{
    public partial class LoginForm : Form
    {
        public User AuthenticatedUser { get; private set; }
        private UserRepository userRepository;

        public LoginForm()
        {
            InitializeComponent();
            userRepository = new UserRepository();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            this.Text = "StarBuko - Login";
            this.CenterToScreen();
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AuthenticatedUser = userRepository.AuthenticateUser(username, password);

            if (AuthenticatedUser != null)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                passwordTextBox.Clear();
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}