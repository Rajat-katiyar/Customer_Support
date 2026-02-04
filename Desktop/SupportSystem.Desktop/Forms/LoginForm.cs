using System;
using System.Drawing;
using System.Windows.Forms;
using SupportSystem.Desktop.Services;

namespace SupportSystem.Desktop.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblMessage;
        private ApiService _apiService;

        public LoginForm()
        {
            _apiService = new ApiService("http://localhost:5097"); // Adjust port if needed
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Customer Support - Login";
            this.Size = new Size(300, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblUser = new Label() { Text = "Username:", Left = 20, Top = 20, Width = 80 };
            txtUsername = new TextBox() { Left = 20, Top = 45, Width = 240 };

            Label lblPass = new Label() { Text = "Password:", Left = 20, Top = 80, Width = 80 };
            txtPassword = new TextBox() { Left = 20, Top = 105, Width = 240, PasswordChar = '*' };

            btnLogin = new Button() { Text = "Login", Left = 20, Top = 150, Width = 240, Height = 35 };
            btnLogin.Click += BtnLogin_Click;

            lblMessage = new Label() { Text = "", Left = 20, Top = 195, Width = 240, ForeColor = Color.Red, TextAlign = ContentAlignment.MiddleCenter };

            this.Controls.Add(lblUser);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lblMessage);
        }

        private async void BtnLogin_Click(object? sender, EventArgs e)
        {
            btnLogin.Enabled = false;
            lblMessage.Text = "Logging in...";
            
            var session = await _apiService.LoginAsync(txtUsername.Text, txtPassword.Text);
            
            if (session != null)
            {
                if (session.Role == "Admin")
                {
                    var adminDash = new AdminDashboard(_apiService, session);
                    adminDash.Show();
                }
                else
                {
                    var userDash = new UserDashboard(_apiService, session);
                    userDash.Show();
                }
                this.Hide();
            }
            else
            {
                lblMessage.Text = "Invalid username or password.";
                btnLogin.Enabled = true;
            }
        }
    }
}
