using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FINAL_PROJECT_Gonato_Buenbrazo
{
    internal class ROAD_MOVE_TOP
    {
        private PictureBox[] obstacles;

        public ROAD_MOVE_TOP(PictureBox[] obstacles)
        {
            this.obstacles = obstacles;
        }

        public void RoadMove()
        {
            foreach (var obstacle in obstacles)
            {
                if (obstacle.Top >= 693)
                {
                    obstacle.Top = 0;
                }
                else
                {
                    obstacle.Top += 4;
                }
            }
        }

    }
}
