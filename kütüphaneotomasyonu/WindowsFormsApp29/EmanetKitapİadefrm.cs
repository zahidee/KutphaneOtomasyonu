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
    public partial class EmanetKitapİadefrm : Form
    {
        public EmanetKitapİadefrm()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=KütüphaneOtomasyonu;Integrated Security=True");
        DataSet daset = new DataSet();

        private void EmanetListele()
        {


            baglanti.Open();

            SqlDataAdapter adtr =
                new SqlDataAdapter("select * from [Emanet Kitaplar]", baglanti);

            adtr.Fill(daset, "EmanetKitaplar");

            dataGridView1.DataSource = daset.Tables["EmanetKitaplar"];

            baglanti.Close();

        }

        private void EmanetKitapİadefrm_Load(object sender, EventArgs e)
        {
            // FORM
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);

            // LABEL
            label1.ForeColor = Color.DimGray;
            label2.ForeColor = Color.DimGray;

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

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.SlateGray;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            // 🔥 SÜTUNLARDA BOŞLUK (ASIL ÇÖZÜM)
            dataGridView1.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            dataGridView1.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.DarkGray;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dataGridView1.RowTemplate.Height = 30;

            dataGridView1.GridColor = Color.Gainsboro;
            dataGridView1.RowHeadersVisible = false;

            dataGridView1.ScrollBars = ScrollBars.Both;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToResizeRows = false;

            // VERİYİ ÇEK (1 KEZ YETER)
            EmanetListele();

            // BUTONLAR (TEK SEFER GRİ)
            Button[] butonlar = { btnTeslimAl, btnİptal };

            foreach (Button btn in butonlar)
            {
                btn.BackColor = Color.Gray;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;

                btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                btn.Height = 40;
                btn.Width = 120;
                btn.Cursor = Cursors.Hand;
            }
            // TESLİM AL
            btnTeslimAl.BackColor = Color.CadetBlue;
            btnTeslimAl.ForeColor = Color.White;
            btnTeslimAl.FlatStyle = FlatStyle.Flat;
            btnTeslimAl.FlatAppearance.BorderSize = 0;

         
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTcAra_TextChanged(object sender, EventArgs e)
        {

            daset.Tables["EmanetKitaplar"].Clear();

            baglanti.Open();

            SqlDataAdapter adtr = new SqlDataAdapter(
                "SELECT * FROM [Emanet Kitaplar] WHERE tc LIKE @tc",
                baglanti);

            adtr.SelectCommand.Parameters.AddWithValue(
                "@tc",
                "%" + txtTcAra.Text + "%");

            adtr.Fill(daset, "EmanetKitaplar");

            baglanti.Close();

            if (txtTcAra.Text == "")
            {
                daset.Tables["EmanetKitaplar"].Clear();
                EmanetListele();
            }

        }

        private void txtBarkodNoAra_TextChanged(object sender, EventArgs e)
        {
            daset.Tables["EmanetKitaplar"].Clear();

            baglanti.Open();

            SqlDataAdapter adtr = new SqlDataAdapter(
                "SELECT * FROM [Emanet Kitaplar] WHERE barkodno LIKE @barkodno",
                baglanti);

            adtr.SelectCommand.Parameters.AddWithValue(
                "@barkodno",
                "%" + txtBarkodNoAra.Text + "%");

            adtr.Fill(daset, "EmanetKitaplar");

            baglanti.Close();

            if (txtBarkodNoAra.Text == "")
            {
                daset.Tables["EmanetKitaplar"].Clear();
                EmanetListele();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("delete from [Emanet Kitaplar] where tc=@tc and barkodno=@barkodno",baglanti);
            komut.Parameters.AddWithValue("@tc", dataGridView1.CurrentRow.Cells["tc"].Value.ToString());
            komut.Parameters.AddWithValue("@barkodno", dataGridView1.CurrentRow.Cells["barkodno"].Value.ToString());
            komut.ExecuteNonQuery();
            SqlCommand komut2=new SqlCommand("update Kitap set stoksayisi=stoksayisi+'" + dataGridView1.CurrentRow.Cells["kitapsayisi"].Value.ToString() +"'where barkodno=@barkodno",baglanti);
            komut2.Parameters.AddWithValue("@barkodno", dataGridView1.CurrentRow.Cells["barkodno"].Value.ToString());
            komut2.ExecuteNonQuery();
            MessageBox.Show("Kitap/lar iade edildi");
            baglanti.Close() ;
            daset.Tables["EmanetKitaplar"].Clear();
            EmanetListele();
        }
    }
}
