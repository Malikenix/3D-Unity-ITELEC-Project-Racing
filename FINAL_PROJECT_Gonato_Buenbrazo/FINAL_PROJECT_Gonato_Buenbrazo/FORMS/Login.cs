using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace FINAL_PROJECT_Gonato_Buenbrazo
{
    public partial class Login : Form
    {

        public Login()
        {
            InitializeComponent();

            this.Opacity = 0;
           
        }
        public string getUsername { get; set; }
        public string getPassword { get; set; }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Timer timer = new Timer();
            timer.Interval = 10; // milliseconds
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
        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (txtBoxUserName.Text == "" && txtBoxUserName.Text == "")
            {
                lblError2.Text = "Please enter your player name and/or password".ToString();
            }

            string userName = txtBoxUserName.Text;
            string passWord = txtBoxPassWord.Text;

            LOGIN_ADMIN playerLogin = new LOGIN_ADMIN(userName, passWord);


            if ((txtBoxUserName.Text == getUsername) && (txtBoxPassWord.Text == getPassword))
            {
                LoadingScreen screen = new LoadingScreen();
                screen.Show();
                this.Hide();
            }
            if ((txtBoxUserName.Text != getUsername) && (txtBoxPassWord.Text != getPassword))
            {
                lblError.Text = "Player not found.".ToString();
            }

            if (playerLogin.PlayerLogValid()) // SUCCESSFUL LOGIN
            {
                LoadingScreen screen = new LoadingScreen();
                screen.Show();
                this.Hide();
            }
            else
            {
                lblError.Text = "Player does not exist.".ToString();
            }
            

            
           
           

           
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void txtBoxUserName_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            lblError2.Text = "";
         
        }

        private void txtBoxPassWord_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            lblError2.Text = "";
        }

        private void txtBoxPassWord_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (Convert.ToInt32(e.KeyChar) == 13)
            {
                string userName = txtBoxUserName.Text;
                string passWord = txtBoxPassWord.Text;

                LOGIN_ADMIN playerLogin = new LOGIN_ADMIN(userName, passWord);
                
                if (playerLogin.PlayerLogValid())
                {
                    LoadingScreen screen = new LoadingScreen();
                    screen.Show();
                    this.Hide();
                }
                else
                {
                    lblError.Text = "Player does not exist.".ToString();
                }

                if (txtBoxUserName.Text == "" && txtBoxPassWord.Text == "")
                {
                    lblError3.Text = "Please enter your player name and password.".ToString();
                }
              

            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            SignUp signUp = new SignUp();
            signUp.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
