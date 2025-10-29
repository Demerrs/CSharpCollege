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
    public partial class AdminControl : Form
    {
        string x;
        SqlConnection con = new SqlConnection(@"Data Source=DEMER\SQLEXPRESS;Initial Catalog=GaraAuto;Integrated Security=True");
        public AdminControl(string y)
        {
            InitializeComponent();
            x = y;
        }
        public void display()
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = ("SELECT * FROM UserRegistration");
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            reportViewer1.LocalReport.DataSources.Clear();
            ReportDataSource source = new ReportDataSource("SetUsers", dt);
            reportViewer1.LocalReport.ReportPath = @"..\..\Users.rdlc";
            reportViewer1.LocalReport.DataSources.Add(source);
            reportViewer1.RefreshReport();
            con.Close();
        }
        private void AdminControl_Load(object sender, EventArgs e)
        {
            display();
            this.reportViewer1.RefreshReport();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var key = "b14ca5898a4e4133bbce2ea2315a1916";
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd = new SqlCommand("select Password from UserRegistration where Name='" + textBox1.Text + "'", con);
            string passw = (string)cmd.ExecuteScalar();
            var decryptedString = AesOperation.DecryptString(key, passw);
            label1.Text = "Parola decriptata: " + decryptedString;
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string rig ="";
            if (comboBox1.SelectedItem == "Admin")
            {
                rig = "tr";
            }
            else if (comboBox1.SelectedItem == "Lucrator")
            {
                rig = "t";
            }
            else if (comboBox1.SelectedItem == "Oaspete")
            {
                rig = "f";
            }
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = ($"UPDATE UserRegistration SET Rights = '{rig}' WHERE Name = '{textBox2.Text}'");
            cmd.ExecuteNonQuery();
            con.Close();
            display();
        }
    }
}
