using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace FINAL_PROJECT_Gonato_Buenbrazo
{
    internal class COINS_SIDE : GAME
    {
        private Random obstacle;
        private PictureBox playerCar;
        private Label lblCoins;
        private PictureBox coin1;
        private PictureBox coin2;
        private PictureBox coin3;
        private PictureBox coin4;


        public COINS_SIDE(PictureBox playerCar, Label lblCoins,
        PictureBox coin1, PictureBox coin2, PictureBox coin3, PictureBox coin4)
        {
            obstacle = new Random();
            this.playerCar = playerCar;
            this.lblCoins = lblCoins;
            this.coin1 = coin1;
            this.coin2 = coin2;
            this.coin3 = coin3;
            this.coin4 = coin4;
        }

        public void CollectCoins()
        {
            int r;

            if (playerCar.Bounds.IntersectsWith(coin1.Bounds))
            {
                CoinsCount(1);
                lblCoins.Text = "C O I N S : " + Coins.ToString();
                r = obstacle.Next(469, 961);
                coin1.Location = new Point(924, r);
            }
            if (playerCar.Bounds.IntersectsWith(coin2.Bounds))
            {
                CoinsCount(1);
                lblCoins.Text = "C O I N S : " + Coins.ToString();
                r = obstacle.Next(469, 961);
                coin2.Location = new Point(924, r);
            }
            if (playerCar.Bounds.IntersectsWith(coin3.Bounds))
            {
                CoinsCount(1);
                lblCoins.Text = "C O I N S : " + Coins.ToString();
                r = obstacle.Next(469, 961);
                coin3.Location = new Point(924, r);
            }
            if (playerCar.Bounds.IntersectsWith(coin4.Bounds))
            {
                CoinsCount(1);
                lblCoins.Text = "C O I N S : " + Coins.ToString();
                r = obstacle.Next(469, 961);
                coin4.Location = new Point(924, r);
            }
        }


        public void CoinsCount(int points)
        {
            Coins += points;
        }
    }
}
