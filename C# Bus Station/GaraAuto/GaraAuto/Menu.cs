using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using System.Media;

namespace GaraAuto
{
    public partial class Menu : Form
    {
        SoundPlayer simpleSound = new SoundPlayer(@"C:\Users\User\Desktop\Practica\classic_hurt.wav");
        public string y = "";
        SqlConnection con = new SqlConnection(@"Data Source=DEMER\SQLEXPRESS;Initial Catalog=GaraAuto;Integrated Security=True");
        public Menu(string x)
        {
            InitializeComponent();
            y = x;
        }

        public void display()
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = ("SELECT * FROM Cursa");
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            reportViewer1.LocalReport.DataSources.Clear();
            ReportDataSource source = new ReportDataSource("DataSet3", dt);
            reportViewer1.LocalReport.ReportPath = @"..\..\Cursa.rdlc";
            reportViewer1.LocalReport.DataSources.Add(source);
            reportViewer1.RefreshReport();
            con.Close();
        }

        private void Menu_Load(object sender, EventArgs e)
        {
            display();
            chs.SelectedIndex = 0;
            this.reportViewer1.RefreshReport();
        }

        private void chs_SelectedIndexChanged(object sender, EventArgs e)
        {
        if (chs.Text == "Cursa")
        {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = ("SELECT * FROM Cursa");
                cmd.ExecuteNonQuery();
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                reportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource source = new ReportDataSource("DataSet3", dt);
                reportViewer1.LocalReport.ReportPath = @"..\..\Cursa.rdlc";
                reportViewer1.LocalReport.DataSources.Add(source);
                reportViewer1.RefreshReport();
                con.Close();
            }
        else if (chs.Text == "Traseu")
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = ("SELECT * FROM Traseu");
                cmd.ExecuteNonQuery();
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                reportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource source = new ReportDataSource("DataSet3", dt);
                reportViewer1.LocalReport.ReportPath = @"..\..\Traseu.rdlc";
                reportViewer1.LocalReport.DataSources.Add(source);
                reportViewer1.RefreshReport();
                con.Close();
            }
        else if (chs.Text == "Transport")
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = ("SELECT * FROM Transport");
                cmd.ExecuteNonQuery();
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                reportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource source = new ReportDataSource("DataSet3", dt);
                reportViewer1.LocalReport.ReportPath = @"..\..\Transport.rdlc";
                reportViewer1.LocalReport.DataSources.Add(source);
                reportViewer1.RefreshReport();
                con.Close();
            }
        else if (chs.Text == "Rezervari")
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = ("SELECT * FROM Rezervari");
                cmd.ExecuteNonQuery();
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                reportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource source = new ReportDataSource("DataSet3", dt);
                reportViewer1.LocalReport.ReportPath = @"..\..\Rezervari.rdlc";
                reportViewer1.LocalReport.DataSources.Add(source);
                reportViewer1.RefreshReport();
                con.Close();
            }
        else if (chs.Text == "Pasageri_Cursa_Lunga")
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = ("SELECT * FROM Pasageri_Cursa_Lunga");
                cmd.ExecuteNonQuery();
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                reportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource source = new ReportDataSource("DataSet3", dt);
                reportViewer1.LocalReport.ReportPath = @"..\..\Pasageri.rdlc";
                reportViewer1.LocalReport.DataSources.Add(source);
                reportViewer1.RefreshReport();
                con.Close();
            }
            else
            {
                simpleSound.Play();
                MessageBox.Show("Choose something!");
            }
        }

        private void addbut_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd = new SqlCommand("select Rights from UserRegistration where Name='" + y + "'", con);
            string rights = (string)cmd.ExecuteScalar();
            string cho = chs.Text;
            if (rights == "tr" || rights == "t")
            {
                
                if (cho == "Cursa")
                {
                    var f1 = new AdaugareCursa(y);
                    f1.Show();
                }
                else if (cho == "Traseu")
                {
                    var f2 = new AdaugareTraseu(y);
                    f2.Show();
                }
                else if (cho == "Transport")
                {
                    var f3 = new AdaugareTransport(y);
                    f3.Show();
                }
                else if (cho == "Rezervari")
                {
                    var f4 = new AdaugareRezervari(y);
                    f4.Show();
                }
                else if (cho == "Pasageri_Cursa_Lunga")
                {
                    var f5 = new AdaugarePasageri(y);
                    f5.Show();
                }
                else
                {
                    simpleSound.Play();
                    MessageBox.Show("Choose something!");
                }
            }
            else
            {
                simpleSound.Play();
                MessageBox.Show("You can't access this!", "Warning!");
            }
            con.Close();
        }

        private void rembut_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd = new SqlCommand("select Rights from UserRegistration where Name='" + y + "'", con);
            string rights = (string)cmd.ExecuteScalar();
            string cho = chs.Text;
            if (rights == "tr" || rights == "t")
            {
                if (cho == "Cursa")
                {
                    var f1 = new StergereCursa(y);
                    f1.Show();
                }
                else if (cho == "Traseu")
                {
                    var f2 = new StergereTraseu(y);
                    f2.Show();
                }
                else if (cho == "Transport")
                {
                    var f3 = new StergereTransport(y);
                    f3.Show();
                }
                else if (cho == "Rezervari")
                {
                    var f4 = new StergereRezervari(y);
                    f4.Show();
                }
                else if (cho == "Pasageri_Cursa_Lunga")
                {
                    var f5 = new StergerePasasgeri(y);
                    f5.Show();
                }
                else
                {
                    simpleSound.Play();
                    MessageBox.Show("Choose something!");
                }
            }
            else
            {
                simpleSound.Play();
                MessageBox.Show("You can't access this!", "Warning!");
            }
            con.Close();
        }

        private void srcbut_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd = new SqlCommand("select Rights from UserRegistration where Name='" + y + "'", con);
            string rights = (string)cmd.ExecuteScalar();
            string cho = chs.Text;
            if (rights == "tr" || rights == "t")
            {
                if (cho == "Cursa")
                {
                    var f1 = new SrcCursa(y);
                    f1.Show();
                }
                else if (cho == "Traseu")
                {
                    var f2 = new SrcTraseu(y);
                    f2.Show();
                }
                else if (cho == "Transport")
                {
                    var f3 = new SrcTransport(y);
                    f3.Show();
                }
                else if (cho == "Rezervari")
                {
                    var f4 = new SrcRezervari(y);
                    f4.Show();
                }
                else if (cho == "Pasageri_Cursa_Lunga")
                {
                    var f5 = new SrcPasageri(y);
                    f5.Show();
                }
                else
                {
                    simpleSound.Play();
                    MessageBox.Show("Choose something!");
                }
            }
            else
            {
                simpleSound.Play();
                MessageBox.Show("You can't access this!", "Warning!");
            }
            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var f = new Sarcini_Practica();
            f.Show();
        }

        private void Menu_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd = new SqlCommand("select Rights from UserRegistration where Name='" + y + "'", con);
            string rights = (string)cmd.ExecuteScalar();
            if (rights == "tr")
            {
                AdminControl ac = new AdminControl(y);
                ac.ShowDialog();
            }
            else
            {
                simpleSound.Play();
                MessageBox.Show("You aren't admin!", "Error!");
            }
            con.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Personal pers = new Personal(y);
            pers.ShowDialog();
        }

        private void button2_MouseHover(object sender, EventArgs e)
        {
            SoundPlayer simpleSound1 = new SoundPlayer(@"C:\Users\User\Desktop\Practica\minecraft-villager-sound-effect.wav");
            simpleSound1.Play();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
