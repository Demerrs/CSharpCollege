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
    public partial class AdaugareTransport : Form
    {
        string x;
        SqlConnection con = new SqlConnection(@"Data Source=DEMER\SQLEXPRESS;Initial Catalog=GaraAuto;Integrated Security=True");
        public AdaugareTransport(string y)
        {
            InitializeComponent();
            x = y;
        }
        public void display()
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
        private void AdaugareTransport_Load(object sender, EventArgs e)
        {
            display();
            this.reportViewer1.RefreshReport();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "insert into Transport values ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + textBox6.Text + "')";
            cmd.ExecuteNonQuery();
            con.Close();
            display();
            MessageBox.Show("Successfuly Added!");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var f = new Menu(x);
            this.Hide();
            f.Show();
        }
    }
}
