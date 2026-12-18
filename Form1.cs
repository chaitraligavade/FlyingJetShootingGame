using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flying_Jet_Shooting_Game
{
    public partial class Form1 : Form
    {

        bool goLeft, goRight, shooting, isGameOver;
        int score;
        int playerSpeed=12;
        int enemySpeed;
        int bulletSpeed;
        Random rnd=new Random();

       

        public Form1()
        {
            InitializeComponent();
            resetGame();
        }

        private void mainGameTimerEvent(object sender, EventArgs e)
        {
            txtScore.Text=score.ToString();

            enemy1.Top += enemySpeed;
            enemy2.Top += enemySpeed;
            enemy3.Top += enemySpeed;

            if(enemy1.Top > 624 || enemy2.Top > 624 || enemy3.Top > 624)
            {
                gameOver();
            }



            //player movement logic starts

            if (goLeft==true && Player.Left > 0)
            {
                Player.Left -= playerSpeed;
            }
            if(goRight==true && Player.Left < 810)
            {
                Player.Left += playerSpeed;
            }
            //player movement logic ends


            if(shooting ==true)
            {
                bulletSpeed = 20;
                bullet.Top -= bulletSpeed;
            }
            else
            {
                bullet.Left = -300;
            }


            if(bullet.Top < -40)
            {
                shooting = false;

            }

            if(bullet.Bounds.IntersectsWith(enemy1.Bounds))
            {
                score += 1;
                enemy1.Top = -450;
                enemy1.Left = rnd.Next(20, 600);
                shooting = false;
            }

            if (bullet.Bounds.IntersectsWith(enemy2.Bounds))
            {
                score += 1;
                enemy2.Top = -650;
                enemy2.Left = rnd.Next(20, 600);
                shooting = false;
            }

            if (bullet.Bounds.IntersectsWith(enemy3.Bounds))
            {
                score += 1;
                enemy3.Top = -750;
                enemy3.Left = rnd.Next(20, 600);
                shooting = false;
            }


            if(score == 5)
            {
                enemySpeed = 10;
            }

            if (score == 10)
            {
                enemySpeed = 15;
            }

            if (score == 20)
            {
                enemySpeed = 20;
            }

        }

        private void keyisdown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Left)
            {
                goLeft = true;
            }
            if(e.KeyCode==Keys.Right)
            {
                goRight = true;
            }

        }

        private void keyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goLeft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                goRight = false;
            }
            if( e.KeyCode == Keys.Space && shooting == false)
            {
                shooting = true;

                bullet.Top = Player.Top - 40;
                bullet.Left = Player.Left + (Player.Width/2);

            }
            if(e.KeyCode == Keys.Enter && isGameOver == true)
            {
                resetGame();
            }

        }

        private void resetGame()
        {
            gameTimer.Start();
            enemySpeed = 6;


            enemy1.Left = rnd.Next(20, 600);
            enemy2.Left = rnd.Next(20, 600);
            enemy3.Left = rnd.Next(20, 600);

            enemy1.Top = rnd.Next(0, 200) * -1;
            enemy2.Top = rnd.Next(0, 500) * -1;
            enemy3.Top = rnd.Next(0, 900) * -1;


            score = 0;
            bulletSpeed= 0;
            bullet.Left = -300;
            shooting = false;

            txtScore.Text=score.ToString();

        }
        private void gameOver()
        {
            gameTimer.Enabled = false;
            MessageBox.Show("Your Score = " + score + " Click OK to play Again");
            score = 0;
            txtScore.Text = "0";
            enemy1.Top = -500;
            enemy2.Top = -900;
            enemy3.Top = -1300;
            bullet.Top = -100;
            bullet.Left = -100; 
            gameTimer.Enabled = true;
        }

       

    }
}
