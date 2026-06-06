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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace WindowsFormsApp29
{
    public partial class KitapListelefrm : Form
    {
        public KitapListelefrm()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=KütüphaneOtomasyonu;Integrated Security=True");
        DataSet daset = new DataSet();
        private void kitaplistele()
        {
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select *from kitap", baglanti);
            adtr.Fill(daset, "kitap");
            dataGridView1.DataSource = daset.Tables["kitap"];
            baglanti.Close();
        }
        private void KitapListelefrm_Load(object sender, EventArgs e)
        {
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

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.RowTemplate.Height = 30;

            // TEXTBOXLAR
            txtBarkodNo.BorderStyle = BorderStyle.FixedSingle;
            txtKitapAdi.BorderStyle = BorderStyle.FixedSingle;
            txtYazar.BorderStyle = BorderStyle.FixedSingle;
            txtYayinevi.BorderStyle = BorderStyle.FixedSingle;
            txtSayfaSayisi.BorderStyle = BorderStyle.FixedSingle;
            txtStokSayisi.BorderStyle = BorderStyle.FixedSingle;
            txtRafNo.BorderStyle = BorderStyle.FixedSingle;
            textBarkodNoAra.BorderStyle = BorderStyle.FixedSingle;

            // COMBOBOX
            comboTuru.FlatStyle = FlatStyle.Flat;

            // BUTONLAR
            btnGuncelle.BackColor = Color.CadetBlue;
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.FlatAppearance.BorderSize = 0;

            btnSil.BackColor = Color.SlateGray;
            btnSil.ForeColor = Color.White;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;

            btnİptal.BackColor = Color.Gainsboro;
            btnİptal.ForeColor = Color.Black;
            btnİptal.FlatStyle = FlatStyle.Flat;
            btnİptal.FlatAppearance.BorderSize = 0;

            kitaplistele();

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            // SÜTUN GENİŞLİKLERİ 
            dataGridView1.Columns["barkodno"].Width = 120;
            dataGridView1.Columns["kitapadi"].Width = 150;
            dataGridView1.Columns["yazar"].Width = 120;
            dataGridView1.Columns["yayinevi"].Width = 120;
            dataGridView1.Columns["sayfasayisi"].Width = 110;
            dataGridView1.Columns["turu"].Width = 100;
            dataGridView1.Columns["stoksayisi"].Width = 110;
            dataGridView1.Columns["rafno"].Width = 100;
            dataGridView1.Columns["aciklama"].Width = 180;
            dataGridView1.Columns["kayittarihi"].Width = 130; ;

            dataGridView1.Columns["barkodno"].HeaderText = "Barkod No";
            dataGridView1.Columns["kitapadi"].HeaderText = "Kitap Adı";
            dataGridView1.Columns["yazar"].HeaderText = "Yazar";
            dataGridView1.Columns["yayinevi"].HeaderText = "Yayınevi";
            dataGridView1.Columns["sayfasayisi"].HeaderText = "Sayfa Sayısı";
            dataGridView1.Columns["turu"].HeaderText = "Türü";
            dataGridView1.Columns["stoksayisi"].HeaderText = "Stok Sayısı";
            dataGridView1.Columns["rafno"].HeaderText = "Raf No";
            dataGridView1.Columns["aciklama"].HeaderText = "Açıklama";
            dataGridView1.Columns["kayittarihi"].HeaderText = "Kayıt Tarihi";
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            DialogResult dialog;
            dialog = MessageBox.Show("Bu kaydı silmek mi istiyorsunuz?", "Sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (dialog == DialogResult.Yes)
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "delete from kitap where barkodno=@barkodno", baglanti);

                komut.Parameters.AddWithValue("@barkodno",
                    dataGridView1.CurrentRow.Cells["barkodno"].Value.ToString());

                komut.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Silme işlemi gerçekleşti");

                daset.Tables["kitap"].Clear();
                kitaplistele();

                foreach (Control item in Controls)
                {
                    if (item is TextBox)
                    {
                        item.Text = "";
                    }
                }
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {

        
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update kitap set kitapadi=@kitapadi,yazar=@yazar,yayinevi=@yayinevi,sayfasayisi=@sayfasayisi,turu=@turu,stoksayisi=@stoksayisi,rafno=@rafno,aciklama=@aciklama where barkodno=@barkodno ", baglanti);
            komut.Parameters.AddWithValue("@barkodno", txtBarkodNo.Text);
            komut.Parameters.AddWithValue("@kitapadi", txtKitapAdi.Text);
            komut.Parameters.AddWithValue("@yazar", txtYazar.Text);
            komut.Parameters.AddWithValue("@yayinevi", txtYayinevi.Text);
            komut.Parameters.AddWithValue("@sayfasayisi", txtSayfaSayisi.Text);
            komut.Parameters.AddWithValue("@turu", comboTuru.Text);
            komut.Parameters.AddWithValue("@stoksayisi", txtStokSayisi.Text);
            komut.Parameters.AddWithValue("@rafno", txtRafNo.Text);
            komut.Parameters.AddWithValue("@aciklama", txtAciklama.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Güncelleme işlemi gerçekleşti");
            daset.Tables["kitap"].Clear();
            kitaplistele();
            foreach (Control item in Controls)
            {
                if (item is TextBox)
                {
                    item.Text = "";
                }
            }
        }

        private void textBarkodNoAra_TextChanged(object sender, EventArgs e)
        {
            daset.Tables["kitap"].Clear();

            baglanti.Open();

            SqlDataAdapter adtr = new SqlDataAdapter(
                "select * from kitap where barkodno like @barkod",
                baglanti);

            adtr.SelectCommand.Parameters.AddWithValue("@barkod",
                "%" + textBarkodNoAra.Text + "%");

            adtr.Fill(daset, "kitap");

            dataGridView1.DataSource = daset.Tables["kitap"];

            baglanti.Close();
        }

        private void txtBarkodNo_TextChanged(object sender, EventArgs e)
        {

            if (txtBarkodNo.Text == "")
            {
                return;
            }

            baglanti.Open();

            SqlCommand komut = new SqlCommand(
            "select * from kitap where barkodno=@barkodno",
            baglanti);

            komut.Parameters.AddWithValue("@barkodno", txtBarkodNo.Text);

            SqlDataReader read = komut.ExecuteReader();

            if (read.Read())
            {
                txtKitapAdi.Text = read["kitapadi"].ToString();
                txtYazar.Text = read["yazar"].ToString();
                txtYayinevi.Text = read["yayinevi"].ToString();
                txtSayfaSayisi.Text = read["sayfasayisi"].ToString();
                comboTuru.Text = read["turu"].ToString();
                txtStokSayisi.Text = read["stoksayisi"].ToString();
                txtRafNo.Text = read["rafno"].ToString();
                txtAciklama.Text = read["aciklama"].ToString();
            }

            read.Close();
            baglanti.Close();
        }

        private void txtBarkodNo_KeyPress(object sender, KeyPressEventArgs e)
        {
      
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("Barkod numarası sadece rakamlardan oluşmalıdır.");
            }
        }

        private void txtKitapAdi_KeyPress(object sender, KeyPressEventArgs e)
        {
      
            if (!char.IsLetter(e.KeyChar) &&
                !char.IsControl(e.KeyChar) &&
                e.KeyChar != ' ')
            {
                e.Handled = true;
                MessageBox.Show("Bu alana sayı girilemez!");
            }
        }

        private void txtYazar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
        !char.IsControl(e.KeyChar) &&
        e.KeyChar != ' ')
            {
                e.Handled = true;
                MessageBox.Show("Bu alana sayı girilemez!");
            }
        }

        private void txtYayinevi_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsLetter(e.KeyChar) &&
                !char.IsControl(e.KeyChar) &&
                e.KeyChar != ' ')
            {
                e.Handled = true;
                MessageBox.Show("Bu alana sayı girilemez!");
            }
        }

        private void txtSayfaSayisi_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("Sadece sayı girilebilir!");
            }
        }

        private void txtStokSayisi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
        e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("Sadece sayı girilebilir!");
            }
        }

        private void txtRafNo_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsLetterOrDigit(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Özel karakter kullanılamaz!");
            }
        }

        private void textBarkodNoAra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("Barkod numarası sadece rakamlardan oluşmalıdır.");
            }
        }
    }
    }
    
    

