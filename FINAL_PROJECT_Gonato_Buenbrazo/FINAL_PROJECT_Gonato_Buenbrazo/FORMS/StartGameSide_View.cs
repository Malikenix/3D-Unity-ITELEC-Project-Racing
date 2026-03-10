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
    public partial class StartGameSide_View : Form
    {
        
        public StartGameSide_View()
        {
            InitializeComponent();
        }

        private void RoadLines_Move1()
        {
            if (p1.Left <= 0)
            {
                p1.Left = 951;
            }
            else if (p2.Left <= 0)
            {
                p2.Left = 951;
            }
            else if (p3.Left <= 0)
            {
                p3.Left = 951;
            }
            else if (p4.Left <= 0)
            {
                p4.Left = 951;
            }
            else if (p5.Left <= 0)
            {
                p5.Left = 951;
            }
            else if (p6.Left <= 0)
            {
                p6.Left = 951;
            }
            else if (p7.Left <= 0)
            {
                p7.Left = 951;
            }
            else if (p8.Left <= 0)
            {
                p8.Left = 951;
            }
            else if (p9.Left <= 0)
            {
                p9.Left = 951;
            }
            else if (p10.Left <= 0)
            {
                p10.Left = 951;
            }
            else
            {
                p1.Left -= 5;
                p2.Left -= 5;
                p3.Left -= 5;
                p4.Left -= 5;
                p5.Left -= 5;
                p6.Left -= 5;
                p7.Left -= 5;
                p8.Left -= 5;
                p9.Left -= 5;
                p10.Left -= 5;
            }

            if (p11.Left <= 0)
            {
                p11.Left = 951;
            }
            else if (p12.Left <= 0)
            {
                p12.Left = 951;
            }
            else if (p13.Left <= 0)
            {
                p13.Left = 951;
            }
            else if (p14.Left <= 0)
            {
                p14.Left = 951;
            }
            else if (p15.Left <= 0)
            {
                p15.Left = 951;
            }
            else if (p16.Left <= 0)
            {
                p16.Left = 951;
            }
            else if (p17.Left <= 0)
            {
                p17.Left = 951;
            }
            else if (p18.Left <= 0)
            {
                p18.Left = 951;
            }
            else if (p19.Left <= 0)
            {
                p19.Left = 951;
            }
            else if (p20.Left <= 0)
            {
                p20.Left = 951;
            }

            else
            {
                p11.Left -= 5;
                p12.Left -= 5;
                p13.Left -= 5;
                p14.Left -= 5;
                p15.Left -= 5;
                p16.Left -= 5;
                p17.Left -= 5;
                p18.Left -= 5;
                p19.Left -= 5;
                p20.Left -= 5;


            }



        }

        private void Start_Tick(object sender, EventArgs e)
        {
            RoadLines_Move1();
            
           


        }

        private int countDown = 3; // Initial countdown value
        private Timer timer;
        private void StartGame_Load(object sender, EventArgs e)
        {
            timer = new Timer();
            timer.Interval = 1000; // 1 second interval
            timer.Tick += Count_Tick;

            timer.Start();


        }

        private void Count_Tick(object sender, EventArgs e)
        {
            countDown--;

            if (countDown >= 1)
            {
                lblLoading.Text = countDown.ToString();
            }
            else
            {
                timer.Stop();
                timer.Tick -= Count_Tick;
                
                SideView_GAME inGame = new SideView_GAME();
                inGame.Show();
                this.Hide();
            }

        }
    }
}
