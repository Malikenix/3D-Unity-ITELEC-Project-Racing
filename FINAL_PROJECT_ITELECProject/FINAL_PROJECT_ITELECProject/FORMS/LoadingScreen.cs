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
    public partial class LoadingScreen : Form
    {
        public LoadingScreen()
        {
            InitializeComponent();
            this.Opacity = 0;
        }
        protected override void OnShown(EventArgs e) // FADE TRANSITION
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
        private void Form1_Load(object sender, EventArgs e)
        {
            loadingTime1.Start();
            progBarLoading.ForeColor = Color.FromArgb(80, 30, 0);
            progBarLoading.BackColor = Color.FromArgb(0, 0, 10);


        }

        private void loadingTime1_Tick(object sender, EventArgs e)
        {
            if (progBarLoading.Value < 100)
            {
                progBarLoading.Value +=4;
                lblPercentLoad.Text = progBarLoading.Value.ToString() + "%";

                
                if (progBarLoading.Value % 80 == 0)
                {
                    System.Threading.Thread.Sleep(1000);
                }
               
            }
            else if (progBarLoading.Value == 100)
            {
                loadingTime1.Stop();
                HomeScreen login = new HomeScreen();
                login.Show();
                this.Hide();
              
            }
        }
    }
}
