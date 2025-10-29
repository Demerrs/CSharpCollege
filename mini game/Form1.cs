using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace labir
{
    public partial class Form1 : Form
    {
        string Movement = "";
        int speed = 5;
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {

        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            if (Movement == "LEFT")
            {
                pictureBox13.Left -= speed;
            }
            if (Movement == "RIGHT")
            {
                pictureBox13.Left += speed;
            }
            if (Movement == "DOWN")
            {
                pictureBox13.Top += speed;
            }
            if (Movement == "UP")
            {
                pictureBox13.Top -= speed;
            }

        }

        private void ButKown(object sender, KeyEventArgs e)
        {
            timer1.Enabled = true;
            if (e.KeyCode == Keys.Down)
            {
                Movement = "DOWN";
            }
            if (e.KeyCode == Keys.Up)
            {
                Movement = "UP";
            }
            if (e.KeyCode == Keys.Left)
            {
                Movement = "LEFT";
            }
            if (e.KeyCode == Keys.Right)
            {
                Movement = "RIGHT";
            }
        }

        private void ButUp(object sender, KeyEventArgs e)
        {
            timer1.Enabled=false;
        }

        public void endGame(string ch)
        {
            if (ch == "WIN")
            {
                label1.Text = "You're THE WINNER!!!";
            }
            if (ch == "LOSE")
            {
                label1.Text = "You lose!!!";
            }
        }
        private void pictureBox14_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
