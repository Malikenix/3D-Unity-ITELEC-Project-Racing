using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FINAL_PROJECT_Gonato_Buenbrazo
{
    internal class CAR_OBSTACLE_SIDE
    {
        private Random obstacle;
        private PictureBox carObstacle1;
        private PictureBox carObstacle2;
        private PictureBox carObstacle3;
        private PictureBox roadObstacle1;
        private PictureBox roadObstacle2;
        private PictureBox coins1;
        private PictureBox coins2;
        private PictureBox coins3;
        private PictureBox coins4;
        private PictureBox taxi;
        private Label lblRush;

        public CAR_OBSTACLE_SIDE(
            PictureBox carObstacle1,
            PictureBox carObstacle2,
            PictureBox carObstacle3,
            PictureBox roadObstacle1,
            PictureBox roadObstacle2,
            PictureBox coins1,
            PictureBox coins2,
            PictureBox coins3,
            PictureBox coins4,
            PictureBox taxi,
            Label lblRush)
        {
            obstacle = new Random();
            this.carObstacle1 = carObstacle1;
            this.carObstacle2 = carObstacle2;
            this.carObstacle3 = carObstacle3;
            this.roadObstacle1 = roadObstacle1;
            this.roadObstacle2 = roadObstacle2;
            this.coins1 = coins1;
            this.coins2 = coins2;
            this.coins3 = coins3;
            this.coins4 = coins4;
            this.taxi = taxi;
            this.lblRush = lblRush;
        }

        public void MoveObstacles()
        {
            int p, q, r;

            if (carObstacle1.Left <= 0)
            {
                p = obstacle.Next(371, 824);
                carObstacle1.Location = new Point(824, p);
            }
            if (carObstacle2.Left <= 3)
            {
                p = obstacle.Next(371, 824);
                carObstacle2.Location = new Point(824, p);
            }
            if (carObstacle3.Left <= 3)
            {
                p = obstacle.Next(371, 824);
                carObstacle3.Location = new Point(924, p);
            }

            if (roadObstacle1.Left <= 0)
            {
                lblRush.Visible = false;
                q = obstacle.Next(469, 961);
                roadObstacle1.Location = new Point(924, q);
            }
            if (roadObstacle2.Left <= 0)
            {
                lblRush.Visible = false;
                q = obstacle.Next(469, 961);
                roadObstacle2.Location = new Point(924, q);
            }

            if (coins1.Left <= 0)
            {
                r = obstacle.Next(469, 961);
                coins1.Location = new Point(924, r);
            }
            if (coins2.Left <= 0)
            {
                r = obstacle.Next(469, 961);
                coins2.Location = new Point(924, r);
            }
            if (coins3.Left <= 0)
            {
                r = obstacle.Next(469, 961);
                coins3.Location = new Point(924, r);
            }
            if (coins4.Left <= 0)
            {
                r = obstacle.Next(469, 961);
                coins4.Location = new Point(924, r);
            }

            if (taxi.Left <= 0)
            {
                r = obstacle.Next(469, 961);
                taxi.Location = new Point(924, r);
            }
            else
            {
                carObstacle1.Left -= 6;
                carObstacle2.Left -= 7;
                carObstacle3.Left -= 5;
                roadObstacle1.Left -= 5;
                roadObstacle2.Left -= 5;
                coins1.Left -= 4;
                coins2.Left -= 5;
                coins3.Left -= 4;
                coins4.Left -= 5;
                taxi.Left -= 5;
            }
        }
    }
}
