using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FINAL_PROJECT_Gonato_Buenbrazo
{
    public class SIDE_CAR_CONTROL
    {
        private PictureBox PlayerCar;

        public SIDE_CAR_CONTROL(PictureBox playerCar)
        {
            PlayerCar = playerCar;
        }

        public void CarController(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                if (PlayerCar.Top > 380)
                {
                    PlayerCar.Top -= 8;
                }
            }
            else if (e.KeyCode == Keys.Down)
            {
                if (PlayerCar.Top < 580)
                {
                    PlayerCar.Top += 8;
                }
            }
            else if (e.KeyCode == Keys.Left)
            {
                if (PlayerCar.Left > 0)
                {
                    PlayerCar.Left -= 8;
                }
            }
            else if (e.KeyCode == Keys.Right)
            {
                if (PlayerCar.Left < 900)
                {
                    PlayerCar.Left += 8;
                }
            }
        }
    }
}
