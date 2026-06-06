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
    public partial class Sıralamafrm : Form
    {
        public Sıralamafrm()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=KütüphaneOtomasyonu;Integrated Security=True");
        DataSet daset = new DataSet();

        private void Sıralamafrm_Load(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlDataAdapter adtr =
                new SqlDataAdapter("select * from Uye order by okunankitapsayisi desc", baglanti);

            adtr.Fill(daset, "Uye");

            dataGridView1.DataSource = daset.Tables["Uye"];

            baglanti.Close();
            label2.Text = "";
            label4.Text = "";
            label2.Text = daset.Tables["Uye"].Rows[0]["adsoyad"].ToString()+"=";
            label2.Text += daset.Tables["Uye"].Rows[0]["okunankitapsayisi"].ToString();
            label4.Text = daset.Tables["Uye"].Rows[dataGridView1.Rows.Count -2]["adsoyad"].ToString() + "=";
            label4.Text += daset.Tables["Uye"].Rows[dataGridView1.Rows.Count -2]["okunankitapsayisi"].ToString();

            // FORM
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);
            this.StartPosition = FormStartPosition.CenterScreen;

            // LABEL
            label1.ForeColor = Color.DimGray;
            label1.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            label2.ForeColor = Color.SlateGray;
            label2.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            label3.ForeColor = Color.DimGray;
            label3.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            label4.ForeColor = Color.SlateGray;
            label4.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // DATAGRIDVIEW
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.GridColor = Color.Gainsboro;

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.SlateGray;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.LightSlateGray;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 243, 247);

            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 30;
            // SCROLLBAR
            dataGridView1.ScrollBars = ScrollBars.Both;

            // YATAY SCROLL AKTİF
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            dataGridView1.ScrollBars = ScrollBars.Both;
        
          
        }
    }
}
