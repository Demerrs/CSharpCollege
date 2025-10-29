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
    public partial class StergereRezervari : Form
    {
        string x;
        SqlConnection con = new SqlConnection(@"Data Source=DEMER\SQLEXPRESS;Initial Catalog=GaraAuto;Integrated Security=True");
        public StergereRezervari(string y)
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
        private void StergereRezervari_Load(object sender, EventArgs e)
        {
            display();
            this.reportViewer1.RefreshReport();
        }

        private void DeleteBut_Click_1(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "delete from Rezervari where ID_Rezervare= ('" + ID.Text + "')";
            cmd.ExecuteNonQuery();
            con.Close();
            display();
            MessageBox.Show("Successfuly deleted!");
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var f = new Menu(x);
            this.Hide();
            f.Show();
        }
    }
}
