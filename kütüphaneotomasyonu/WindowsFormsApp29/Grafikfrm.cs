using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp29
{
    public partial class Grafikfrm : Form
    {
        public Grafikfrm()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=KütüphaneOtomasyonu;Integrated Security=True");
        DataSet daset = new DataSet();
        private void Grafikfrm_Load(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "select adsoyad, okunankitapsayisi from uye",
                baglanti
            );

            SqlDataReader read = komut.ExecuteReader();

            while (read.Read())
            {
                chart1.Series["Okunan Kitap Sayısı"]
                    .Points.AddXY(
                        read["adsoyad"].ToString(),
                        read["okunankitapsayisi"]
                    );
            }

            read.Close();
            baglanti.Close();

           
            // FORM
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);
            this.StartPosition = FormStartPosition.CenterScreen;

            // CHART GENEL
            chart1.BackColor = Color.White;
            chart1.BorderlineColor = Color.Gainsboro;
            chart1.BorderlineDashStyle =
                System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;

            // GRAFİK ALANI
            chart1.ChartAreas[0].BackColor = Color.White;

            chart1.ChartAreas[0].AxisX.LabelStyle.Font =
                new Font("Segoe UI", 9);

            chart1.ChartAreas[0].AxisY.LabelStyle.Font =
                new Font("Segoe UI", 9);

            chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.Gainsboro;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.Gainsboro;

            chart1.ChartAreas[0].AxisX.LineColor = Color.SlateGray;
            chart1.ChartAreas[0].AxisY.LineColor = Color.SlateGray;

            // SÜTUN RENGİ
            chart1.Series["Okunan Kitap Sayısı"].Color = Color.SlateGray;
            chart1.Series["Okunan Kitap Sayısı"].Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            chart1.Series["Okunan Kitap Sayısı"].IsValueShownAsLabel = true;

            // LEGEND
            chart1.Legends[0].Font = new Font("Segoe UI", 9, FontStyle.Bold);
            chart1.Legends[0].BackColor = Color.White;
        }
    }
}
