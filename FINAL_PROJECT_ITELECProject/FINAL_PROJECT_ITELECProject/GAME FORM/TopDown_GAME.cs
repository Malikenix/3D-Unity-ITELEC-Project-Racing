using FINAL_PROJECT_Gonato_Buenbrazo.CLASSES;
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

    public partial class TopDown_GAME : Form
    {
        // PlayerHit Shake Effect
        private const int ShakeIntensity = 8;
        private const int ShakeDuration = 500;
        private const int ShakeInterval = 20;

        private ROAD_MOVE_TOP road;
        private PictureBox[] roadLines;

        private CAR_OBSTACLE_TOP carObstacle;


        private Random random;
        private Timer shakeTimer;
        private Point originalLocation;

        // Class Instantiation...
        GAME game = new GAME();
        SCORE score = new SCORE();
        LIVES lives = new LIVES();
        COINS_TOP coins;
        public TopDown_GAME()
        {
            InitializeComponent();


            roadLines = new PictureBox[]{ t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16};
            road = new ROAD_MOVE_TOP(roadLines);

            carObstacle = new CAR_OBSTACLE_TOP(CarObstacle1, CarObstacle2, CarObstacle3, RoadObstacle1, RoadObstacle2, Coin1, Coin2, Coin3, Coin4, lblRush);

            coins = new COINS_TOP(PlayerCar, lblCoins, Coin1, Coin2, Coin3, Coin4);

            random = new Random();
            originalLocation = Location;

            shakeTimer = new Timer();
            shakeTimer.Interval = ShakeInterval;
            shakeTimer.Tick += ScreenShake_Tick;

            lives.RemainingLives = lives.MaxLives;

        }

        private void GameRuntime_Tick(object sender, EventArgs e) // GAME TIMER EVENTS...
        {
            // FORM FUNCTIONING METHODS...
            PlayerCollision();
            

            // CLASS FUNCTIONING METHODS
            road.RoadMove();
            carObstacle.MoveObstacles();
            coins.CollectCoins();


        }



        private void ScreenShake_Tick(object sender, EventArgs e)
        {
            int dx = random.Next(-ShakeIntensity, ShakeIntensity);
            int dy = random.Next(-ShakeIntensity, ShakeIntensity);
            Location = new Point(originalLocation.X + dx, originalLocation.Y + dy);
        }
        private void UpdateLivesUI()
        {


            lives.LivesCount(lives.MaxLives, lives.RemainingLives);
            Life1.Visible = lives.RemainingLives >= 3;
            Life2.Visible = lives.RemainingLives >= 2;
            Life3.Visible = lives.RemainingLives >= 1;
        }

        private void PlayerHit()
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


            UpdateLivesUI();


            if (lives.RemainingLives <= 0)
            {
                // Game over logic
                btnNewGame.Visible = true;

                GameOver.Stop();
                lblGameOver.Visible = true;
                lblPlayerCoins.Visible = true;
                lblPlayerScore.Visible = true;
                lblPlayerScore.Visible = true;
                lblCoins.Visible = true;
                lblTotalScore.Visible = true;
                lblTotalCoins.Visible = true;
                lbldisplaySore.Visible = true;
                lbldisplayCoins.Visible = true;

                lblTotalScore.Text = "" + score.Score;
                lblTotalCoins.Text = "" + coins.Coins;

                Status.Visible = false;
                lblPlayerScore.Visible = false;
                lblPlayerCoins.Visible = false;
                lblScore.Visible = false;
                lblCoins.Visible = false;
                CarObstacle1.Visible = false;
                CarObstacle2.Visible = false;
                CarObstacle3.Visible = false;
                RoadObstacle1.Visible = false;
                RoadObstacle2.Visible = false;

                Coin1.Visible = false;
                Coin2.Visible = false;
                Coin3.Visible = false;
                Coin4.Visible = false;

                CarObstacle1.Left -= 0;
                CarObstacle2.Left -= 0;
                CarObstacle3.Left -= 0;
                RoadObstacle1.Left -= 0;
                RoadObstacle2.Left -= 0;
                Coin1.Left -= 0;
                Coin2.Left -= 0;
                Coin3.Left -= 0;
                Coin4.Left -= 0;




            }
        }

        Random obstacle = new Random();
        int r;
        private void PlayerCollision()
        {
            if (PlayerCar.Bounds.IntersectsWith(CarObstacle1.Bounds))
            {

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


        }

      
        private void PlayerScore_Count() // PLAYER SCORE COUNT
        {

            for (int i = 0; i < 2; i++)
            {
                score.ScoreCount(1);

            }

            lblScore.Text = "" + score.Score.ToString();

            if (game.Score >= 1000) // GAME SPEED INCREASE LVL 1
            {
                for (int i = 0; i < 3; i++)
                {
                    score.ScoreCount(1);

                }

                lblPlayerScore.Text = "S C O R E : " + score.Score.ToString();

                t1.Top += 5;
                t2.Top += 5;
                t3.Top += 5;
                t4.Top += 5;
                t5.Top += 5;
                t6.Top += 5;
                t7.Top += 5;
                t8.Top += 5;
                t9.Top += 5;
                t10.Top += 5;
                t11.Top += 5;
                t12.Top += 5;
                t13.Top += 5;
                t14.Top += 5;
                t15.Top += 5;
                t16.Top += 5;

                CarObstacle1.Top += 4;
                CarObstacle2.Top += 5;
                CarObstacle3.Top += 4;
                RoadObstacle1.Top += 4;
                RoadObstacle2.Top += 4;
                Coin1.Top += 4;
                Coin2.Top += 5;
                Coin3.Top += 4;
                Coin4.Top += 5;




            }
            
            if (game.Score >= 3000) // GAME SPEED INCREASE LVL 1
            {
                for (int i = 0; i < 4; i++)
                {
                    score.ScoreCount(1);

                }

                lblPlayerScore.Text = "S C O R E : " + score.Score.ToString();

                t1.Top += 7;
                t2.Top += 7;
                t3.Top += 7;
                t4.Top += 7;
                t5.Top += 7;
                t6.Top += 7;
                t7.Top += 7;
                t8.Top += 7;
                t9.Top += 7;
                t10.Top += 7;
                t11.Top += 7;
                t12.Top += 7;
                t13.Top += 7;
                t14.Top += 7;
                t15.Top += 7;
                t16.Top += 7;

                CarObstacle1.Top += 7;
                CarObstacle2.Top += 7;
                CarObstacle3.Top += 7;
                RoadObstacle1.Top += 7;
                RoadObstacle2.Top += 7;
                Coin1.Top += 7;
                Coin2.Top += 7;
                Coin3.Top += 7;
                Coin4.Top += 7;




            }

            if (game.Score >= 5000) // GAME SPEED INCREASE LVL 1
            {
                for (int i = 0; i < 4; i++)
                {
                    score.ScoreCount(1);

                }

                lblPlayerScore.Text = "S C O R E : " + score.Score.ToString();

                t1.Top += 8;
                t2.Top += 8;
                t3.Top += 8;
                t4.Top += 8;
                t5.Top += 8;
                t6.Top += 8;
                t7.Top += 8;
                t8.Top += 8;
                t9.Top += 8;
                t10.Top += 8;
                t11.Top += 8;
                t12.Top += 8;
                t13.Top += 8;
                t14.Top += 8;
                t15.Top += 8;
                t16.Top += 8;

                CarObstacle1.Top += 8;
                CarObstacle2.Top += 8;
                CarObstacle3.Top += 8;
                RoadObstacle1.Top += 8;
                RoadObstacle2.Top += 8;
                Coin1.Top += 8;
                Coin2.Top += 8;
                Coin3.Top += 8;
                Coin4.Top += 8;




            }

        }

        private void TopDown_GAME_KeyDown(object sender, KeyEventArgs e)
        {
            TOP_CAR_CONTROL control = new TOP_CAR_CONTROL(PlayerCar);
            control.CarController(e);
        }

        private void GameOver_Tick(object sender, EventArgs e)
        {
            PlayerScore_Count();
        }

        private void TopDown_GAME_Load(object sender, EventArgs e)
        {
           
        }

        private void QuitGame_Click(object sender, EventArgs e)
        {
            LoadingScreen load = new LoadingScreen();
            load.Show();
            this.Hide();
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            StartGameTop_Down start = new StartGameTop_Down();
            start.Show();
            this.Hide();
        }

        private void lblRush_Click(object sender, EventArgs e)
        {

        }
    }

   
}
