using System;
using System.Windows.Forms;
using System.Media;
using System.Drawing.Text;

namespace FINAL_PROJECT_Gonato_Buenbrazo
{
    public partial class HomeScreen : Form
    {
        private SoundPlayer soundPlayer;
        private bool isGameMusicPlaying = false;
        public HomeScreen()
        {
            InitializeComponent();
            soundPlayer = new SoundPlayer();
        }

        protected override void OnShown(EventArgs e) // FADE TRANSITION
        {
            base.OnShown(e);

            Timer timer = new Timer();
            timer.Interval = 5; // milliseconds
            timer.Tick += (sender, args) =>
            {
                if (this.Opacity < 1)
                {
                    this.Opacity += 0.05;
                }
                else
                {
                    timer.Stop();
                    timer.Dispose();
                }
            };

            timer.Start();
        }
        private void ToggleMusic_Click(object sender, EventArgs e) // Toggle Music on/off
        {
            if (isGameMusicPlaying)
            {
                // Pause Music
                soundPlayer.Stop();
                isGameMusicPlaying = false;
            }
            else
            {
                // Play Music
                string musicFilePath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\FINAL_PROJECT Gonato_Buenbrazo\GameMusic.wav";
                soundPlayer.SoundLocation = musicFilePath;
                soundPlayer.Play();
                isGameMusicPlaying = true;
            }

            MusicUpdate();
        }

        private void MusicUpdate()
        {
            if (isGameMusicPlaying)
            {
                ToggleMusic.Image = Properties.Resources.soundOn1;
            }
            else
            {
                ToggleMusic.Image = Properties.Resources.soundOff1;
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            PerspectiveSelection select = new PerspectiveSelection();
            select.Show();
            this.Hide();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void lblLoading_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void HomeScreen_Load(object sender, EventArgs e)
        {
            string musicFilePath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\FINAL_PROJECT Gonato_Buenbrazo\GameMusic.wav";
            soundPlayer.SoundLocation = musicFilePath;
            soundPlayer.Play();
            isGameMusicPlaying = true;
        }
    }
}
