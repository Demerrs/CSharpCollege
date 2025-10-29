using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GaraAuto
{
    public partial class Sarcini_Practica : Form
    {
        public Sarcini_Practica()
        {
            InitializeComponent();
        }

        private void Sarcini_Practica_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var f = new EnterData();
            f.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var f = new Rezervare();
            f.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            var f = new TipTransport();
            f.Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            var f = new ApartineTraseu();
            f.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            var f = new DestinatieCursa();
            f.Show();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            var f = new ListaDupaData();
            f.Show();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            var f = new CursaLoc();
            f.Show();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            var f = new ListDest();
            f.Show();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            var f = new ListPasageriData();
            f.Show();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            var f = new Export_Excel();
            f.Show();
        }
    }
}
