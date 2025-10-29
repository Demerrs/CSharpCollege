using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.Data.SqlClient;

namespace GaraAuto
{
    public partial class Logare : Form
    {
        public string setdata = "";
        SqlConnection con = new SqlConnection(@"Data Source=DEMER\SQLEXPRESS;Initial Catalog=GaraAuto;Integrated Security=True");
        public Logare()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SoundPlayer simpleSound = new SoundPlayer(@"C:\Users\User\Desktop\Practica\rick-astley-never-gonna-give-you-up.wav");

            if (textBox2.Text != string.Empty || textBox1.Text != string.Empty)
            {
                var key = "b14ca5898a4e4133bbce2ea2315a1916";
                var encryptedString = AesOperation.EncryptString(key, textBox2.Text);
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd = new SqlCommand("select * from UserRegistration where Name='" + textBox1.Text + "' and Password='" + encryptedString + "'", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    dr.Close();
                    this.Hide();
                    simpleSound.Stop();
                    Menu menu = new Menu(textBox1.Text);
                    menu.ShowDialog();
                    con.Close();
                }
                else
                {
                    dr.Close();
                    MessageBox.Show("No Account avilable with this username and password ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Label label2 = new Label();
                    label2.Text = "Never Gonna Give You Up!";
                    label2.Location = new Point(160, 15);
                    label2.AutoSize = true;
                    label2.Font = new Font("MV Boli", 16);
                    label2.ForeColor = Color.Red;
                    label2.Padding = new Padding(5);
                    label2.BackColor = Color.Transparent;
                    this.Controls.Add(label2);
                    simpleSound.Play();
                    con.Close();
                }
            }
            else
            {
                MessageBox.Show("Please enter value in all field.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                con.Close();
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
            } 
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }

        private void Logare_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SoundPlayer simpleSound = new SoundPlayer(@"C:\Users\User\Desktop\Practica\rick-astley-never-gonna-give-you-up.wav");
            simpleSound.Stop();
            var f = new Register();
            f.ShowDialog();
        }
    }
}
