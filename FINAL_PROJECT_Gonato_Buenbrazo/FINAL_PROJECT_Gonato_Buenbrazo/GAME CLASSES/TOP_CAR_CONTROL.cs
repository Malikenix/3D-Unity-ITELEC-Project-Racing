using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FINAL_PROJECT_Gonato_Buenbrazo
{
  public class TOP_CAR_CONTROL
    {
        private PictureBox PlayerCar;

        public TOP_CAR_CONTROL(PictureBox playerCar)
        {
            PlayerCar = playerCar;
        }

        public void CarController(KeyEventArgs e)
        {
            int formWidth = 431;
            int formHeight = 736;

            if (e.KeyCode == Keys.Up)
            {
                if (PlayerCar.Top > 0)
                {
                    PlayerCar.Top -= 8;
                }
            }
            else if (e.KeyCode == Keys.Down)
            {
                if (PlayerCar.Top < formHeight - PlayerCar.Height)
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
                if (PlayerCar.Left < formWidth - PlayerCar.Width)
                {
                    PlayerCar.Left += 8;
                }
            }
        }
    }
}
