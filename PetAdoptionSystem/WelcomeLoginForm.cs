using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PetAdoptionSystem
{
    public partial class WelcomeLoginForm : Form
    {
        public WelcomeLoginForm()
        {
            InitializeComponent();
        }

        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Check if both fields are empty
            if (string.IsNullOrWhiteSpace(username) &&
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter both your username and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            // Check if username is empty
            else if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show(
                    "Please enter your username.",
                    "Missing Username",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            // Check if password is empty
            else if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your password.",
                    "Missing Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            // Validate admin credentials
            else if (username == "user123" && password == "12345")
            {
                DashboardForm dashboard = new DashboardForm();
                dashboard.Show();
                this.Hide();
            }

            // Incorrect credentials
            else
            {
                MessageBox.Show(
                    "The username or password you entered is incorrect. Please try again.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnContinueVisitor_Click(object sender, EventArgs e)
        {
            BrowsePetsForm browsePets = new BrowsePetsForm(false); //false means the user is a visitor
            browsePets.Show();
            this.Hide();
        }
    }
}
