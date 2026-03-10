using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FINAL_PROJECT_Gonato_Buenbrazo
{
    internal class ROAD_MOVE_SIDE
    {
        private PictureBox[] pArray1;
        private PictureBox[] pArray2;

        public ROAD_MOVE_SIDE(PictureBox[] pArray1, PictureBox[] pArray2)
        {
            this.pArray1 = pArray1;
            this.pArray2 = pArray2;
        }

        public void RoadMove()
        {
            RoadMove(pArray1);
            RoadMove(pArray2);
        }

        private void RoadMove(PictureBox[] pictureBoxes)
        {
            foreach (PictureBox pictureBox in pictureBoxes)
            {
                if (pictureBox.Left <= 0)
                {
                    pictureBox.Left = 951;
                }
                else
                {
                    pictureBox.Left -= 5;
                }
            }
        }
    }
}
