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
    public partial class EmanetKitapListelefrm : Form
    {
        public EmanetKitapListelefrm()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=KütüphaneOtomasyonu;Integrated Security=True");
        DataSet daset = new DataSet();

        private void EmanetKitapListelefrm_Load(object sender, EventArgs e)
        {
            EmanetListele();
            comboBox1.SelectedIndex = 0;
            // FORM
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);

            // DATAGRIDVIEW
            dataGridView1.BorderStyle = BorderStyle.None;

            dataGridView1.BackgroundColor = Color.White;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 243, 247);

            dataGridView1.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor =
                Color.SlateGray;

            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.LightSlateGray;

            dataGridView1.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dataGridView1.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dataGridView1.RowTemplate.Height = 30;

           

            dataGridView1.GridColor = Color.Gainsboro;

            dataGridView1.RowHeadersVisible = false;

            // COMBOBOX
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.BackColor = Color.White;
            comboBox1.Font = new Font("Segoe UI", 10);

            // LABEL
            label1.ForeColor = Color.DimGray;
            label1.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // SÜTUN İSİMLERİ
            dataGridView1.Columns["tc"].HeaderText = "TC";
            dataGridView1.Columns["adsoyad"].HeaderText = "Ad Soyad";
            dataGridView1.Columns["yas"].HeaderText = "Yaş";
            dataGridView1.Columns["telefon"].HeaderText = "Telefon";
            dataGridView1.Columns["kitapadi"].HeaderText = "Kitap Adı";
            dataGridView1.Columns["yazar"].HeaderText = "Yazar";
            dataGridView1.Columns["yayinevi"].HeaderText = "Yayınevi";
            dataGridView1.Columns["sayfasayisi"].HeaderText = "Sayfa Sayısı";

            // SÜTUN GENİŞLİKLERİ
            dataGridView1.Columns["tc"].Width = 140;
            dataGridView1.Columns["adsoyad"].Width = 180;
            dataGridView1.Columns["yas"].Width = 60;
            dataGridView1.Columns["telefon"].Width = 140;
            dataGridView1.Columns["kitapadi"].Width = 150;
            dataGridView1.Columns["yazar"].Width = 120;
            dataGridView1.Columns["yayinevi"].Width = 130;
            dataGridView1.Columns["sayfasayisi"].Width = 120;
            // SCROLLBAR
            dataGridView1.ScrollBars = ScrollBars.Both;

            // YATAY SCROLL AKTİF OLSUN
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

        }

        private void EmanetListele()
        {
            
                baglanti.Open();

                SqlDataAdapter adtr =
                    new SqlDataAdapter("select * from [Emanet Kitaplar]", baglanti);

                adtr.Fill(daset, "EmanetKitaplar");

                dataGridView1.DataSource = daset.Tables["EmanetKitaplar"];

                baglanti.Close();
            }

    private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (daset.Tables["EmanetKitaplar"] != null)
            {
                daset.Tables["EmanetKitaplar"].Clear();
            }

            if (comboBox1.SelectedIndex == 0)
            {
                EmanetListele();
                comboBox1.SelectedIndexChanged -= comboBox1_SelectedIndexChanged;

                comboBox1.SelectedIndex = 0;

                comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                daset.Tables["EmanetKitaplar"].Clear();

                baglanti.Open();

                SqlDataAdapter adtr = new SqlDataAdapter(
                    "select * from [Emanet Kitaplar] " +
                    "where TRY_CONVERT(datetime, iadetarihi, 104) < @tarih",
                    baglanti);

                adtr.SelectCommand.Parameters.AddWithValue("@tarih", DateTime.Now);

                adtr.Fill(daset, "EmanetKitaplar");

                dataGridView1.DataSource = daset.Tables["EmanetKitaplar"];

                baglanti.Close();
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                daset.Tables["EmanetKitaplar"].Clear();

                baglanti.Open();

                SqlDataAdapter adtr = new SqlDataAdapter(
                    "select * from [Emanet Kitaplar] " +
                    "where TRY_CONVERT(datetime, iadetarihi, 104) >= @tarih",
                    baglanti);

                adtr.SelectCommand.Parameters.AddWithValue("@tarih", DateTime.Now);

                adtr.Fill(daset, "EmanetKitaplar");

                dataGridView1.DataSource = daset.Tables["EmanetKitaplar"];

                baglanti.Close();
            }
        }
    }
}