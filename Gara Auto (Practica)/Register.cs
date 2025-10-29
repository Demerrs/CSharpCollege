using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.IO;
namespace GaraAuto
{
    public partial class Register : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=DEMER\SQLEXPRESS;Initial Catalog=GaraAuto;Integrated Security=True");
        public Register()
        {
            InitializeComponent();
        }

        private void Register_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
            textBox3.UseSystemPasswordChar = true;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
                textBox3.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
                textBox3.UseSystemPasswordChar = true;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string s1, s2, s3, s4, s5;
            s1 = textBox1.Text;
            s2 = textBox2.Text;
            s3 = textBox3.Text;
            s4 = textBox4.Text;
            s5 = textBox5.Text;
            var key = "b14ca5898a4e4133bbce2ea2315a1916";
            var encryptedString = AesOperation.EncryptString(key, textBox2.Text);
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            if (textBox3.Text != string.Empty || textBox2.Text != string.Empty || textBox1.Text != string.Empty || textBox4.Text != string.Empty || textBox5.Text != string.Empty)
            {
                if (s1.Length<=50 && s2.Length<=50 && s3.Length <= 50 && s4.Length <= 50 && s5.Length <= 50) {
                    if (textBox2.Text == textBox3.Text)
                    {
                        cmd = new SqlCommand("select * from UserRegistration where Name='" + textBox1.Text + "'", con);
                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            dr.Close();
                            MessageBox.Show("Username Already exist please try another ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            dr.Close();
                            DateTime datat = DateTime.Now;
                            cmd = new SqlCommand($"insert into UserRegistration values ('{textBox1.Text}','{textBox4.Text}', '{textBox5.Text}', '{encryptedString}', '{datat}', 'f')", con);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Your Account is created . Please login now.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please enter both password same ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Too many characters!", "WARNING!");
                }
            }
            else
            {
                MessageBox.Show("Please enter value in all field.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}