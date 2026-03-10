using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FINAL_PROJECT_Gonato_Buenbrazo.CLASSES
{
    internal class CAR_OBSTACLE_TOP
    {
        private Random obstacle;
        private PictureBox carObstacle1;
        private PictureBox carObstacle2;
        private PictureBox carObstacle3;
        private PictureBox roadObstacle1;
        private PictureBox roadObstacle2;
        private PictureBox coin1;
        private PictureBox coin2;
        private PictureBox coin3;
        private PictureBox coin4;
        private Label lblRush;

        public CAR_OBSTACLE_TOP(PictureBox carObstacle1, PictureBox carObstacle2, PictureBox carObstacle3,
            PictureBox roadObstacle1, PictureBox roadObstacle2, PictureBox coin1, PictureBox coin2,
            PictureBox coin3, PictureBox coin4, Label lblRush)
        {
            obstacle = new Random();
            this.carObstacle1 = carObstacle1;
            this.carObstacle2 = carObstacle2;
            this.carObstacle3 = carObstacle3;
            this.roadObstacle1 = roadObstacle1;
            this.roadObstacle2 = roadObstacle2;
            this.coin1 = coin1;
            this.coin2 = coin2;
            this.coin3 = coin3;
            this.coin4 = coin4;
            this.lblRush = lblRush;
        }

        public void MoveObstacles()
        {
            int p, q;

            if (carObstacle1.Bottom >= 736)
            {
                p = obstacle.Next(0, 431 - carObstacle2.Width);
                q = obstacle.Next(-carObstacle2.Height, -1);
                carObstacle1.Location = new Point(p, q);
            }
            if (carObstacle2.Bottom >= 736)
            {
                lblRush.Visible = false;
                p = obstacle.Next(0, 431 - carObstacle2.Width);
                q = obstacle.Next(-carObstacle2.Height, -1);
                carObstacle2.Location = new Point(p, q);
            }
            if (carObstacle3.Bottom >= 736)
            {
                p = obstacle.Next(0, 431 - carObstacle2.Width);
                q = obstacle.Next(-carObstacle2.Height, -1);
                carObstacle3.Location = new Point(p, q);
            }

            if (roadObstacle1.Bottom >= 736)
            {
                p = obstacle.Next(0, 431 - carObstacle2.Width);
                q = obstacle.Next(-carObstacle2.Height, -1);
                roadObstacle1.Location = new Point(p, q);
            }
            if (roadObstacle2.Bottom >= 736)
            {
                p = obstacle.Next(0, 431 - carObstacle2.Width);
                q = obstacle.Next(-carObstacle2.Height, -1);
                roadObstacle2.Location = new Point(p, q);
            }
            if (coin1.Bottom >= 736)
            {
                p = obstacle.Next(0, 431 - carObstacle2.Width);
                q = obstacle.Next(-carObstacle2.Height, -1);
                coin1.Location = new Point(p, q);
            }
            if (coin2.Bottom >= 736)
            {
                p = obstacle.Next(0, 431 - carObstacle2.Width);
                q = obstacle.Next(-carObstacle2.Height, -1);
                coin2.Location = new Point(p, q);
            }
            if (coin3.Bottom >= 736)
            {
                p = obstacle.Next(0, 431 - carObstacle2.Width);
                q = obstacle.Next(-carObstacle2.Height, -1);
                coin3.Location = new Point(p, q);
            }
            if (coin4.Bottom >= 736)
            {
                p = obstacle.Next(0, 431 - carObstacle2.Width);
                q = obstacle.Next(-carObstacle2.Height, -1);
                coin4.Location = new Point(p, q);
            }

            else
            {
                carObstacle1.Top += 4;
                carObstacle2.Top += 5;
                carObstacle3.Top += 4;
                roadObstacle1.Top += 4;
                roadObstacle2.Top += 4;
                coin1.Top += 4;
                coin2.Top += 5;
                coin3.Top += 4;
                coin4.Top += 5;

            }
        }
    }
}
