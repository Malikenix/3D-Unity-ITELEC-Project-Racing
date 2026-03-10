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
    public partial class StartGameTop_Down : Form
    {
        public StartGameTop_Down()
        {
            InitializeComponent();
        }

        private void Start_Tick(object sender, EventArgs e)
        {
            GameMove();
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

                TopDown_GAME Game = new TopDown_GAME();
                Game.Show();
                this.Hide();
            }
        }

        private void GameMove()
        {
            if (t1.Top >= 693)
            {
                t1.Top = 0;
            }
            else if (t2.Top >= 693)
            {
                t2.Top = 0;
            }
            else if (t3.Top >= 693)
            {
                t3.Top = 0;
            }
            else if (t4.Top >= 693)
            {
                t4.Top = 0;
            }
            else if (t5.Top >= 693)
            {
                t5.Top = 0;
            }
            else if (t6.Top >= 693)
            {
                t6.Top = 0;
            }
            else if (t7.Top >= 693)
            {
                t7.Top = 0;
            }
            else if (t8.Top >= 693)
            {
                t8.Top = 0;
            }
            else if (t9.Top >= 693)
            {
                t9.Top = 0;
            }
            else if (t10.Top >= 693)
            {
                t10.Top = 0;
            }
            else if (t11.Top >= 693)
            {
                t11.Top = 0;
            }
            else if (t12.Top >= 693)
            {
                t12.Top = 0;
            }
            else if (t13.Top >= 693)
            {
                t13.Top = 0;
            }
            else if (t14.Top >= 693)
            {
                t14.Top = 0;
            }
            else if (t15.Top >= 693)
            {
                t15.Top = 0;
            }
            else if (t16.Top >= 693)
            {
                t16.Top = 0;
            }
            else
            {
                t1.Top += 4;
                t2.Top += 4;
                t3.Top += 4;
                t4.Top += 4;
                t5.Top += 4;
                t6.Top += 4;
                t7.Top += 4;
                t8.Top += 4;
                t9.Top += 4;
                t10.Top += 4;
                t11.Top += 4;
                t12.Top += 4;
                t13.Top += 4;
                t14.Top += 4;
                t15.Top += 4;
                t16.Top += 4;
            }



        }

        private int countDown = 3; // Initial countdown value
        private Timer timer;
        
     

        private void StartGameTop_Down_Load(object sender, EventArgs e)
        {
            timer = new Timer();
            timer.Interval = 1000; // 1 second interval
            timer.Tick += Count_Tick;

            timer.Start();
        }
    }
}
