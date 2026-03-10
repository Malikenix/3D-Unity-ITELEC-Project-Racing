using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using Timer = System.Windows.Forms.Timer;

namespace FINAL_PROJECT_Gonato_Buenbrazo
{
   
    public partial class SideView_GAME : Form
    {
        // PlayerHit Shake Effect
        private const int ShakeIntensity = 8;
        private const int ShakeDuration = 500;
        private const int ShakeInterval = 20;

        private Random random;
        private Timer shakeTimer;
        private Point originalLocation;



        // Class Instantiation...
        GAME game = new GAME();
        COINS_SIDE coins;
        SCORE score = new SCORE();
        LIVES lives = new LIVES();
        ROAD_MOVE_SIDE road;
        CAR_OBSTACLE_SIDE car;
     

        
        public SideView_GAME()
        {
            InitializeComponent();

            PictureBox[] pArray1 = new PictureBox[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10 };
            PictureBox[] pArray2 = new PictureBox[] { p11, p12, p13, p14, p15, p16, p17, p18, p19, p20 };

            road = new ROAD_MOVE_SIDE(pArray1, pArray2);

            car = new CAR_OBSTACLE_SIDE(CarObstacle1,CarObstacle2, CarObstacle3,RoadObstacle1,RoadObstacle2, Coins1, Coins2, Coins3, Coins4,Taxi,lblRush);

            coins = new COINS_SIDE(PlayerCar, lblCoins, Coins1, Coins2, Coins3, Coins4);

            random = new Random();
            originalLocation = Location;

            shakeTimer = new Timer();
            shakeTimer.Interval = ShakeInterval;
            shakeTimer.Tick += ScreenShake_Tick;

            btnNewGame.Visible = false;
           
            lbldisplayScore.Visible = false;
            lbldisplayCoins.Visible = false;
            lblTotalScore.Visible = false;
            lblTotalCoins.Visible = false;
            lives.RemainingLives = lives.MaxLives;

        }
      
         private void GameRuntime_Tick(object sender, EventArgs e) // IN GAME TIMER EVENTS
        {

            // CLASS FUNCTIONING METHODS...
            road.RoadMove();
            car.MoveObstacles();
            coins.CollectCoins();

            // FORM FUNCTIONING METHODS..
            PlayerCollision();
           

        }

        private void Lives_Count() // PLAYER LIVES COUNTER...
        {
            
            lives.LivesCount(lives.MaxLives, lives.RemainingLives);
            Life1.Visible = lives.RemainingLives >= 3;
            Life2.Visible = lives.RemainingLives >= 2;
            Life3.Visible = lives.RemainingLives >= 1;
        }

        private void PlayerHit() //PLAYER COLLISION EVENTS...
        {
           
            lives.RemainingLives--;

            originalLocation = Location; 
            shakeTimer.Start();

           
            var stopTimer = new Timer();
            stopTimer.Interval = ShakeDuration;
            stopTimer.Tick += (s, args) =>
            {
                stopTimer.Stop();
                shakeTimer.Stop();
                Location = originalLocation; 
            };
            stopTimer.Start();

           
            Lives_Count();
            
            
            if (lives.RemainingLives <= 0)
            {
                // GAME OVER...
                btnNewGame.Visible = true;

                GameOver.Stop();
                lblGameOver.Visible = true;
                lbldisplayCoins.Visible = true;
                lbldisplayScore.Visible = true;
                lblPlayerScore.Visible = true;
                lblCoins.Visible = true;
                lblTotalScore.Visible = true;
                lblTotalCoins.Visible = true;

                lblTotalScore.Text = "" + score.Score;
                lblTotalCoins.Text = "" + coins.Coins;

                Status.Visible = false;
                lblPlayerScore.Visible = false;
                lblCoins.Visible = false;
                CarObstacle1.Visible = false;
                CarObstacle2.Visible = false;
                CarObstacle3.Visible = false;
                RoadObstacle1.Visible = false;
                RoadObstacle2.Visible = false;
                Taxi.Visible = false;
                Coins1.Visible = false;
                Coins2.Visible = false;
                Coins3.Visible = false;
                Coins4.Visible = false;

             




            }


        }

        private void PlayerCollision() //PLAYER COLLISION EVENTS...
        {
            Random obstacle = new Random();
            int r;

            if (PlayerCar.Bounds.IntersectsWith(CarObstacle1.Bounds))
            {
                // Executes PlayerHit Method...
                PlayerHit(); 
                r = obstacle.Next(469, 961);
                CarObstacle1.Location = new Point(924, r);
            }
            if (PlayerCar.Bounds.IntersectsWith(CarObstacle2.Bounds))
            {
                PlayerHit();
                r = obstacle.Next(469, 961);
                CarObstacle2.Location = new Point(924, r);
            }
            if (PlayerCar.Bounds.IntersectsWith(CarObstacle3.Bounds))
            {
                PlayerHit();
                r = obstacle.Next(469, 961);
                CarObstacle3.Location = new Point(924, r);
            }
            if (PlayerCar.Bounds.IntersectsWith(RoadObstacle1.Bounds))
            {
                PlayerHit();
                r = obstacle.Next(469, 961);
                RoadObstacle1.Location = new Point(924, r);
            }
            if (PlayerCar.Bounds.IntersectsWith(RoadObstacle2.Bounds))
            {
                PlayerHit();
                r = obstacle.Next(469, 961);
                RoadObstacle2.Location = new Point(924, r);
            }
            if (PlayerCar.Bounds.IntersectsWith(Taxi.Bounds))
            {
                PlayerHit();
                r = obstacle.Next(469, 961);
                Taxi.Location = new Point(924, r);
            }

        }
       

        private void Game_Load(object sender, EventArgs e)
        {
          
            lbldisplayScore.Visible = false;
            lbldisplayCoins.Visible = false;
            lblTotalScore.Visible = false;
            lblTotalCoins.Visible = false;

        }

        private void PlayerScore_Count() // PLAYER SCORE COUNTER...
        {
            
            for (int i = 0; i < 2; i++)
            {
                score.ScoreCount(1);

            }

            lblPlayerScore.Text = "S C O R E : " + score.Score.ToString();

            if (score.Score >= 1000) // GAME SPEED INCREASE LVL 1
            {
                for (int i = 0; i < 3; i++)
                {
                    score.ScoreCount(1);

                }

                lblPlayerScore.Text = "S C O R E : " + score.Score.ToString();

                p1.Left -= 7;
                p2.Left -= 7;
                p3.Left -= 7;
                p4.Left -= 7;
                p5.Left -= 7;
                p6.Left -= 7;
                p7.Left -= 7;
                p8.Left -= 7;
                p9.Left -= 7;
                p10.Left -= 7;
                p11.Left -= 7;
                p12.Left -= 7;
                p13.Left -= 7;
                p14.Left -= 7;
                p15.Left -= 7;
                p16.Left -= 7;
                p17.Left -= 7;
                p18.Left -= 7;
                p19.Left -= 7;
                p20.Left -= 7;
                CarObstacle1.Left -= 7;
                CarObstacle2.Left -= 8;
                CarObstacle3.Left -= 6;
                RoadObstacle1.Left -= 6;
                RoadObstacle2.Left -= 6;
                Coins1.Left -= 5;
                Coins2.Left -= 6;
                Coins3.Left -= 5;
                Coins4.Left -= 6;
                Taxi.Left -= 6;

            }
            
            if (score.Score >= 2000) // GAME SPEED INCREASE LVL 2
            {
                for (int i = 0; i < 4; i++)
                {
                    score.ScoreCount(1);

                }

                lblPlayerScore.Text = "S C O R E : " + score.Score.ToString();

                p1.Left -= 9;
                p2.Left -= 9;
                p3.Left -= 9;
                p4.Left -= 9;
                p5.Left -= 9;
                p6.Left -= 9;
                p7.Left -= 9;
                p8.Left -= 9;
                p9.Left -= 9;
                p10.Left -= 9;
                p11.Left -= 9;
                p12.Left -= 9;
                p13.Left -= 9;
                p14.Left -= 9;
                p15.Left -= 9;
                p16.Left -= 9;
                p17.Left -= 9;
                p18.Left -= 9;
                p19.Left -= 9;
                p20.Left -= 9;
                CarObstacle1.Left -= 8;
                CarObstacle2.Left -= 9;
                CarObstacle3.Left -= 7;
                RoadObstacle1.Left -= 7;
                RoadObstacle2.Left -= 7;
                Coins1.Left -= 6;
                Coins2.Left -= 7;
                Coins3.Left -= 6;
                Coins4.Left -= 7;
                Taxi.Left -= 7;

            }

            if (score.Score >= 4000) // GAME SPEED INCREASE LVL 3
            {
                for (int i = 0; i < 6; i++)
                {
                    score.ScoreCount(1);

                }

                lblPlayerScore.Text = "S C O R E : " + score.Score.ToString();

                p1.Left -= 10;
                p2.Left -= 10;
                p3.Left -= 10;
                p4.Left -= 10;
                p5.Left -= 10;
                p6.Left -= 10;
                p7.Left -= 10;
                p8.Left -= 10;
                p9.Left -= 10;
                p10.Left -= 10;
                p11.Left -= 10;
                p12.Left -= 10;
                p13.Left -= 10;
                p14.Left -= 10;
                p15.Left -= 10;
                p16.Left -= 10;
                p17.Left -= 10;
                p18.Left -= 10;
                p19.Left -= 10;
                p20.Left -= 10;
                CarObstacle1.Left -= 9;
                CarObstacle2.Left -= 10;
                CarObstacle3.Left -= 8;
                RoadObstacle1.Left -= 8;
                RoadObstacle2.Left -= 8;
                Coins1.Left -= 7;
                Coins2.Left -= 8;
                Coins3.Left -= 9;
                Coins4.Left -= 10;
                Taxi.Left -= 8;

            }

            if (score.Score >= 8000) // GAME SPEED INCREASE LVL 4
            {
                for (int i = 0; i < 7; i++)
                {
                    score.ScoreCount(1);

                }

                lblPlayerScore.Text = "S C O R E : " + score.Score.ToString();

                p1.Left -= 12;
                p2.Left -= 12;
                p3.Left -= 12;
                p4.Left -= 12;
                p5.Left -= 12;
                p6.Left -= 12;
                p7.Left -= 12;
                p8.Left -= 12;
                p9.Left -= 12;
                p10.Left -= 12;
                p11.Left -= 12;
                p12.Left -= 12;
                p13.Left -= 12;
                p14.Left -= 12;
                p15.Left -= 12;
                p16.Left -= 12;
                p17.Left -= 12;
                p18.Left -= 12;
                p19.Left -= 12;
                p20.Left -= 12;
                CarObstacle1.Left -= 11;
                CarObstacle2.Left -= 12;
                CarObstacle3.Left -= 10;
                RoadObstacle1.Left -= 10;
                RoadObstacle2.Left -= 10;
                Coins1.Left -= 9;
                Coins2.Left -= 10;
                Coins3.Left -= 11;
                Coins4.Left -= 12;
                Taxi.Left -= 10;

            }


        }
       

        private void Game_Paint(object sender, PaintEventArgs e)
        {

        }

     

        private void Game_KeyDown(object sender, KeyEventArgs e) // PLAYER CONTROL ARROW KEYS
        {

           SIDE_CAR_CONTROL control = new SIDE_CAR_CONTROL(PlayerCar);
           control.CarController(e);


        }

        private void RoadScapes_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {

        }

        private void QuitGame_Click(object sender, EventArgs e)
        {
            LoadingScreen load = new LoadingScreen();
            load.Show();
            this.Hide();
        }

       

        private void GameOver_Tick(object sender, EventArgs e)
        {

            PlayerScore_Count();

        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            StartGameSide_View start = new StartGameSide_View();
            start.Show();
            this.Hide();
        }

        private void ScreenShake_Tick(object sender, EventArgs e)
        {
            int dx = random.Next(-ShakeIntensity, ShakeIntensity);
            int dy = random.Next(-ShakeIntensity, ShakeIntensity);
            Location = new Point(originalLocation.X + dx, originalLocation.Y + dy);
        }

        private void lblRush_Click(object sender, EventArgs e)
        {

        }
    }
}
