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

namespace GaraAuto
{
    public partial class SrcRezervari : Form
    {
        string x;
        SqlConnection con = new SqlConnection(@"Data Source=DEMER\SQLEXPRESS;Initial Catalog=GaraAuto;Integrated Security=True");
        public SrcRezervari(string y)
        {
            InitializeComponent();
            x = y;
        }
        public void display()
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
        private void SrcRezervari_Load(object sender, EventArgs e)
        {
            display();
            this.reportViewer1.RefreshReport();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            string f = comboBox1.Text;
            string g = textBox1.Text;
            cmd.CommandText = ($"select * from Rezervari where {f} = @data");
            cmd.Parameters.Add(new SqlParameter("data", g));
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

        private void button2_Click(object sender, EventArgs e)
        {
            display();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var f = new Menu(x);
            this.Hide();
            f.Show();
        }
    }
}
