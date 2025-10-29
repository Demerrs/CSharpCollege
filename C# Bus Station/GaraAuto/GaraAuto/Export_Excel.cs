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
using static System.Net.Mime.MediaTypeNames;
using System.IO;
using Microsoft.Reporting.WinForms;

namespace GaraAuto
{
    public partial class Export_Excel : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=DEMER\SQLEXPRESS;Initial Catalog=GaraAuto;Integrated Security=True");
        public Export_Excel()
        {
            InitializeComponent();
        }
        public void display()
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = ("SELECT DISTINCT Punct_Pornire, Punct_Trecere, Punct_Stationare FROM Cursa GROUP BY Punct_Pornire, Punct_Trecere, Punct_Stationare;");
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            reportViewer1.LocalReport.DataSources.Clear();
            ReportDataSource source = new ReportDataSource("DataSet3",dt);
            reportViewer1.LocalReport.ReportPath = @"..\..\PopularCursa.rdlc";
            reportViewer1.LocalReport.DataSources.Add(source);
            reportViewer1.RefreshReport();
            con.Close();
        }
        private void Export_Excel_Load(object sender, EventArgs e)
        {
            display();
            this.reportViewer1.RefreshReport();
            this.reportViewer1.RefreshReport();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
