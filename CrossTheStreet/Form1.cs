using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CrossTheStreet
{
    public partial class Form1 : Form
    {
        PictureBox[] cars = new PictureBox[5];

        int playerSpeed = 10;
        int carSpeed = 12;


        public Form1()
        {
            InitializeComponent();
            SetupGame();
        }

        private void SetupGame()
        {
            player.Location = new Point(this.ClientSize.Width / 2 - player.Width
                / 2, this.ClientSize.Height - player.Height - 10);
            this.Controls.Add(player);

            Random rnd = new Random();

            for (int i = 0; i < cars.Length; i++)
            {
                cars[i] = new PictureBox();
                cars[i].Size = new Size(60, 40);
                string imagePath = Path.Combine(Application.StartupPath, "Images", "auto.png");

                if (!File.Exists(imagePath))
                {
                    imagePath = Path.GetFullPath(
                        Path.Combine(Application.StartupPath, @"..\..\Images\auto.png")
                    );
                }

                if (!File.Exists(imagePath))
                {
                    MessageBox.Show("No encuentro la imagen del auto en: " + imagePath);
                    return;
                }

                cars[i].Image = Image.FromFile(imagePath);
                cars[i].SizeMode = PictureBoxSizeMode.StretchImage;
                cars[i].Location = new Point(-100 * (i + 1), 100 * (i + 1));
                this.Controls.Add(cars[i]);
            }

            gameTimer.Interval = 20;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            this.KeyDown += Form1_KeyDown;

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up && player.Top > 0)
            {
                player.Top -= playerSpeed;
            }
            else if (e.KeyCode == Keys.Down && player.Bottom < this.ClientSize.Height)
            {
                player.Top += playerSpeed;
            }
            else if (e.KeyCode == Keys.Left && player.Left > 0)
            {
                player.Left -= playerSpeed;
            }
            else if (e.KeyCode == Keys.Right && player.Right < this.ClientSize.Width)
            {
                player.Left += playerSpeed;
            }
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < cars.Length; i++)
            {
                cars[i].Left += carSpeed;

                if (cars[i].Left > this.ClientSize.Width)
                {
                    cars[i].Left = -cars[i].Width;
                }

                if (cars[i].Bounds.IntersectsWith(player.Bounds))
                {
                    gameTimer.Stop();
                    MessageBox.Show("¡Perdiste RATOOOON! Te chocó un auto.");
                    this.Close();
                }
            }

            if (player.Top <= 0)
            {
                gameTimer.Stop();
                MessageBox.Show("¡Ganaste RATI! Cruzaste la calle.");
                this.Close();
            }
        }

       
    }
}
