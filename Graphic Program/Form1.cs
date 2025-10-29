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

namespace Lab_10
{
    public partial class Form1 : Form
    {
        string[] numejucator = new string[100];
        string[] post = new string[100];
        string[] CNP = new string[100];
        string[] DataN = new string[100];
        string[] Varsta = new string[100];
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            Button Btn = new Button();

            //string[] GetFiles("..\\echipe\\" + textBox1.Text);
            string h = "..\\DATA_pro\\" + comboBox1.Text + "\\";
            Console.WriteLine(h);
            string[] files = Directory.GetFiles("..\\DATA_pro\\" + comboBox1.Text + "\\", "*.txt");
            /*  for (int i = 0; i < files.Length; i++)
              {
                  //  numejucator[].Length = files.Length;
                  Console.WriteLine( comboBox1.Text);
                  using (var reader = new StreamReader("..\\" + comboBox1.Text + "\\" + files[i]))
                  {
                      // skip
                      numejucator[i] = reader.ReadLine();
                      post[i] = reader.ReadLine();
                      DataN[i] = reader.ReadLine();
                      Varsta[i] = reader.ReadLine();
                      Console.WriteLine("pozitie " + post[i]);

                  }
                  CNP[i] = files[i].Replace(".txt", ""); ;
                  string istr = i.ToString();



                  Btn.Name = "btn" + istr;
                  Btn.Text = numejucator[i];

                  Btn.Visible = false;

                  Btn.Click += new EventHandler(this.button_click);
                 // flowLayoutPanel1.Controls.Add(Btn);

              }
            */
            for (int i = 0; i < files.Length; i++)
            {
                files[i] = files[i].Replace(h, "");

                Console.WriteLine(" Jucator    " + files[i]);


            }




            for (int i = 0; i < files.Length; i++)
            {
                // int o = i;
                //  numejucator[].Length = files.Length;

                using (var reader = new StreamReader("..\\DATA_pro\\" + comboBox1.Text + "\\" + files[i]))
                {
                    // skip
                    numejucator[i] = reader.ReadLine();
                    post[i] = reader.ReadLine();
                    DataN[i] = reader.ReadLine();
                    Varsta[i] = reader.ReadLine();
                    Console.WriteLine("pozitie " + post[i]);

                }
                CNP[i] = files[i].Replace(".txt", ""); ;
                string istr = i.ToString();

                Button newButton = new Button();
                // if (newButton == null)
                // {
                newButton.Name = "btn" + istr;
                newButton.Text = numejucator[i];
                newButton.Name = "btn" + istr;
                newButton.Visible = true;
                newButton.BackColor = Color.AliceBlue;
                newButton.ForeColor = Color.Black;


                newButton.Dock = DockStyle.Top;
                newButton.BringToFront();
                newButton.Click += new EventHandler(this.button_click);
                //  if (Btn.Text != newButton.Text)
                flowLayoutPanel1.Controls.Add(newButton);
                //   }
                //else newButton.Visible = false;

            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            // saveFileDialog1.Filter = "File|*.txt";
            // saveFileDialog1.Title = "Save an text File";
            // saveFileDialog1.ShowDialog();
            Form2 form2 = new Form2();
            form2.ShowDialog();
            MessageBox.Show(Form2.val);

            if (!Directory.Exists("..\\Desktop\\Lab 10\\DATA" + Form2.val))
            {
                Directory.CreateDirectory("..\\Desktop\\Lab 10\\DATA" + Form2.val);
            }
            else MessageBox.Show("Directory already exists!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
           // SaveFileDialog saveFileDialog1 = new SaveFileDialog();
           // saveFileDialog1.Filter = "*.txt";
           // saveFileDialog1.Title = "Save an text File";
           // saveFileDialog1.ShowDialog();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            /* string[] files = Directory.GetDirectories(@"C:\Users\User\Desktop\Lab 10\DATA");

             foreach (var file in files)
             {
                 comboBox1.Items.Add(file);
             }

             if (comboBox1.SelectedItem == @"C:\Users\User\Desktop\Lab 10\DATA\Barcelona")
             {
                 string[] filess = Directory.GetFiles(@"C:\Users\User\Desktop\Lab 10\DATA\Barcelona");
                 foreach (var file in filess)
                 {
                     MessageBox.Show(file);
                     listBox1.Items.Add(file);
                     MessageBox.Show(file);
                 }
             }; */

            string[] dirs = Directory.GetDirectories("..\\DATA_pro", "*", SearchOption.TopDirectoryOnly);
            Console.WriteLine("The number of directories starting with p is {0}.", dirs.Length);

            for (int i = 0; i < dirs.Length; i++)
            {
                dirs[i] = dirs[i].Replace("..\\DATA_pro\\", "");
                Console.WriteLine(" Echipe " + dirs[i]);
            }

            for (int i = 0; i < dirs.Length; i++)
            {
                comboBox1.Items.Add(dirs[i]);
            }


            int directoryCount = System.IO.Directory.GetDirectories("..\\DATA_pro").Length;
            for (int i = 0; i < directoryCount; i++)
            {

            }

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void button_click(object sender, EventArgs e)
        {
            string[] files = Directory.GetFiles("..\\DATA_pro\\" + comboBox1.Text + "\\", "*.txt");
            Button btn = sender as Button;
            for (int i = 0; i < files.Length; i++)
            {
                if (btn.Text == numejucator[i])
                {

                    textBox1.Text = numejucator[i];
                    textBox2.Text = post[i];
                    dateTimePicker1.Value = Convert.ToDateTime(DataN[i]);
                    textBox3.Text = CNP[i];
                    textBox4.Text = Varsta[i];
                }
            }
            //textBox1.Text = numejucator;


        }
    }
}
