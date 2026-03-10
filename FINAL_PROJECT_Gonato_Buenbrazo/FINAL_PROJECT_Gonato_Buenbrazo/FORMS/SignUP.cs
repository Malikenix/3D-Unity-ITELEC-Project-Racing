using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FINAL_PROJECT_Gonato_Buenbrazo
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
            this.Opacity = 0;
        }
        protected override void OnShown(EventArgs e) // Form Fade Transition
        {
            base.OnShown(e);

            Timer timer = new Timer();
            timer.Interval = 10; 
            timer.Tick += (sender, args) =>
            {
                if (this.Opacity < 1)
                {
                    this.Opacity += 0.05;
                }
                else
                {
                    timer.Stop();
                    timer.Dispose();
                }
            };

            timer.Start();
        }
        private void btnSignUp_Click(object sender, EventArgs e)

        {
            Login login = new Login();

            string password = txtBoxpassWord.Text; // Checks password length must be 8 characters long.
            if (password.Length >= 8)
            {
                if (txtBoxConfirmPassWord.Text != txtBoxpassWord.Text)
                {
                    lblError2.Text = "Password didn't match.";
                }
                else
                {
                    // Password is valid and matches, Account created successfully, proceeds to login.
                    this.Hide();
                    AccountCreatedSuccessPopup account = new AccountCreatedSuccessPopup();
                    account.ShowDialog();

                    login.getUsername = txtBoxUserName.Text;
                    login.getPassword = txtBoxConfirmPassWord.Text;
                    login.Show();
                }
            
                
            }
            else
            {
                lblError.Text = "Password must be at least 8 characters long.";
               
                if (txtBoxUserName.Text == "" && txtBoxpassWord.Text == "")
                {
                    lblError.Text = "Please enter you username and password.".ToString();
                }

            }
            if (txtBoxpassWord.Text.Length == 8 && txtBoxpassWord.Text != txtBoxConfirmPassWord.Text)
            {
                lblError2.Text = "Password didn't match.";
            }

        }

        private void SignUp_Load(object sender, EventArgs e)
        {

        }

        private void txtBoxUserName_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
        }

        private void txtBoxpassWord_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
        }

        private void txtBoxConfirmPassWord_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ShowPass_CheckedChanged(object sender, EventArgs e)
        {

            if (ShowPass.Checked)
            {
                txtBoxpassWord.PasswordChar = '\0';
            }
            else
            {
                txtBoxpassWord.PasswordChar = '*';
            }
        }

        private void ShowPass_Click(object sender, EventArgs e)
        {
            
        }
    }
}
