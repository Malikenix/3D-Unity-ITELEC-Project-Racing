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
    public partial class GameIntroLoad : Form
    {
        public GameIntroLoad()
        {
            InitializeComponent();

            this.Opacity = 0;
        }
        protected override void OnShown(EventArgs e) // FADE TRANSITION
        {
            base.OnShown(e);

            Timer timer = new Timer();
            timer.Interval = 50; // milliseconds
            timer.Tick += (sender, args) =>
            {
                if (this.Opacity < 1)
                {
                    this.Opacity += 0.06;
                }
                else
                {
                    timer.Stop();
                    timer.Dispose();

                    System.Threading.Thread.Sleep(3000);

                    Login login = new Login();
                    login.Show();
                    this.Hide();
                }
            };

            timer.Start();
        }
        private void GameIntroLoad_Load(object sender, EventArgs e)
        {

        }
    }
}
