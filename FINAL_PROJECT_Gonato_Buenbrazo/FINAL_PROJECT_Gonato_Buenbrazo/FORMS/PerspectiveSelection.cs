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
    public partial class PerspectiveSelection : Form
    {
        public PerspectiveSelection()
        {
            InitializeComponent();
            this.Opacity = 0;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Timer timer = new Timer();
            timer.Interval = 5; // milliseconds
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
        private void btntopDown_Click(object sender, EventArgs e)
        {
            StartGameTop_Down start = new StartGameTop_Down();
            start.Show();
            this.Hide();
        }

        private void btnsideView_Click(object sender, EventArgs e)
        {
            StartGameSide_View start = new StartGameSide_View();
            start.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {


            HomeScreen home = new HomeScreen();
            home.Show();
            this.Hide();


        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
