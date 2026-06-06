using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp29
{
    public partial class EmanetKitapVerfrm : Form
    {
        public EmanetKitapVerfrm()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=KütüphaneOtomasyonu;Integrated Security=True");
        DataSet daset = new DataSet();
        private void btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void sepetlistele()
        {
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select *from sepet ",baglanti);
            adtr.Fill(daset,"sepet");
            dataGridView1.DataSource = daset.Tables["sepet"];
            baglanti.Close();

        }

      
        private void kitapsayisi()
        {
       
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "select ISNULL(sum(kitapsayisi),0) from sepet",
                baglanti);

            lblKitapSayi.Text = komut.ExecuteScalar().ToString();

            baglanti.Close();
        }
              
        
        private void EmanetKitapVerfrm_Load(object sender, EventArgs e)
        {
            // FORM
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);

            // GROUPBOX
            grpUyeBilgi.ForeColor = Color.SlateGray;
            grpKitapBilgi.ForeColor = Color.SlateGray;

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

            dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.LightSlateGray;

            dataGridView1.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.RowTemplate.Height = 30;

            // EKLE
            btnEkle.BackColor = Color.CadetBlue;
            btnEkle.ForeColor = Color.White;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.FlatAppearance.BorderSize = 0;

            // SİL
            btnSil.BackColor = Color.SlateGray;
            btnSil.ForeColor = Color.White;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;

            // TESLİM ET
            btnTeslimEt.BackColor = Color.CadetBlue;
            btnTeslimEt.ForeColor = Color.White;
            btnTeslimEt.FlatStyle = FlatStyle.Flat;
            btnTeslimEt.FlatAppearance.BorderSize = 0;

            // İPTAL
            btnİptal.BackColor = Color.Gainsboro;
            btnİptal.ForeColor = Color.Black;
            btnİptal.FlatStyle = FlatStyle.Flat;
            btnİptal.FlatAppearance.BorderSize = 0;

            sepetlistele();
            kitapsayisi();
        }

        private void txtTcAra_TextChanged(object sender, EventArgs e)
        {
            if (txtTcAra.Text.Length > 11)
            {
                MessageBox.Show("TC en fazla 11 haneli olabilir!");

                txtTcAra.Text = txtTcAra.Text.Substring(0, 11);

                txtTcAra.SelectionStart = txtTcAra.Text.Length;

                return;
            }

            baglanti.Open();
            SqlCommand komut = new SqlCommand("select *from uye where tc like'"+txtTcAra.Text+"'", baglanti);
            SqlDataReader read = komut.ExecuteReader();
            while (read.Read())
            {
                txtAdSoyad.Text = read["adsoyad"].ToString();
                txtYas.Text = read["yas"].ToString();
                txtTelefon.Text = read["telefon"].ToString();
                
            }
            baglanti.Close();

            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("select sum(kitapsayisi) from [Emanet Kitaplar] where tc='"+txtTcAra.Text+"'",baglanti);
            lblKayitliKitap.Text = komut2.ExecuteScalar().ToString();
            baglanti.Close() ;
            if (txtTcAra.Text == "")
            {
                foreach (Control item in grpUyeBilgi.Controls)
                {
                    if (item is TextBox)
                    {
                        item.Text = "";
                    }
                 
                }
                lblKayitliKitap.Text = "";

            }
        }

        private void txtBarkodNo_TextChanged(object sender, EventArgs e)
        {
            if (txtBarkodNo.Text == "")
            {
                txtKitapAdi.Clear();
                txtYazar.Clear();
                txtYayinevi.Clear();
                txtSayfaSayisi.Clear();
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
            }
            else
            {
                txtKitapAdi.Clear();
                txtYazar.Clear();
                txtYayinevi.Clear();
                txtSayfaSayisi.Clear();
            }

            baglanti.Close();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            DialogResult dialog;
            dialog = MessageBox.Show("Kayıt silinsin mi?","Uyarı",MessageBoxButtons.YesNo,MessageBoxIcon.Information);
            if (dialog == DialogResult.Yes)
            {
                  baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "delete from sepet where barkodno=@barkodno",
                baglanti);

            komut.Parameters.AddWithValue("@barkodno",
                dataGridView1.CurrentRow.Cells["barkodno"].Value.ToString());

            komut.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Silme işlemi yapıldı", "Silme İşlemi");

            daset.Tables["sepet"].Clear();

            sepetlistele();

            lblKitapSayi.Text = "";

            kitapsayisi();
            }
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek kitabı seçin.");
                return;
            }

          
        }

        private void btnTeslimEt_Click(object sender, EventArgs e)
        {
            if (lblKitapSayi.Text!="")
            {
                if ((lblKayitliKitap.Text == "" && int.Parse(lblKitapSayi.Text) <= 3) ||
    (lblKayitliKitap.Text != "" &&
    int.Parse(lblKayitliKitap.Text) + int.Parse(lblKitapSayi.Text) <= 3))
                {
                    if (txtTcAra.Text!=""&&txtAdSoyad.Text!=""&& txtYas.Text!=""&& txtTelefon.Text!="")
                    {
                        for (int i = 0; i < dataGridView1.Rows.Count-1; i++)
                        {
                            baglanti.Open();
                            int istenenAdet = int.Parse(dataGridView1.Rows[i].Cells["kitapsayisi"].Value.ToString());
                            string barkodNo = dataGridView1.Rows[i].Cells["barkodno"].Value.ToString();

                            SqlCommand stokKontrol = new SqlCommand(
                                "select stoksayisi from kitap where barkodno=@barkodno",
                                baglanti);

                            stokKontrol.Parameters.AddWithValue("@barkodno", barkodNo);

                            int mevcutStok = Convert.ToInt32(stokKontrol.ExecuteScalar());

                            if (istenenAdet > mevcutStok)
                            {
                                MessageBox.Show(
                                    "Stokta yeterli kitap yok!\n" +
                                    "Mevcut stok: " + mevcutStok +
                                    "\nİstenen adet: " + istenenAdet,
                                    "Uyarı",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                baglanti.Close();
                                return;
                            }
                            SqlCommand komut = new SqlCommand("insert into [Emanet Kitaplar](tc,adsoyad,yas,telefon,barkodno,kitapadi,yazar,yayinevi,sayfasayisi,kitapsayisi,teslimtarihi,iadetarihi)values(@tc,@adsoyad,@yas,@telefon,@barkodno,@kitapadi,@yazar,@yayinevi,@sayfasayisi,@kitapsayisi,@teslimtarihi,@iadetarihi)", baglanti);
                            komut.Parameters.AddWithValue("@tc",txtTcAra.Text);
                            komut.Parameters.AddWithValue("@adsoyad", txtAdSoyad.Text);
                            komut.Parameters.AddWithValue("@yas", txtYas.Text);
                            komut.Parameters.AddWithValue("@telefon", txtTelefon.Text);
                            komut.Parameters.AddWithValue("@barkodno",dataGridView1.Rows[i].Cells["barkodno"].Value.ToString());
                            komut.Parameters.AddWithValue("@kitapadi", dataGridView1.Rows[i].Cells["kitapadi"].Value.ToString());
                            komut.Parameters.AddWithValue("@yazar", dataGridView1.Rows[i].Cells["yazar"].Value.ToString());
                            komut.Parameters.AddWithValue("@yayinevi", dataGridView1.Rows[i].Cells["yayinevi"].Value.ToString());
                            komut.Parameters.AddWithValue("@sayfasayisi", dataGridView1.Rows[i].Cells["sayfasayisi"].Value.ToString());
                            komut.Parameters.AddWithValue("@kitapsayisi", dataGridView1.Rows[i].Cells["kitapsayisi"].Value.ToString());
                            DateTime teslim = Convert.ToDateTime(dataGridView1.Rows[i].Cells["teslimtarihi"].Value);

                            DateTime iade = Convert.ToDateTime(dataGridView1.Rows[i].Cells["iadetarihi"].Value);

                            komut.Parameters.AddWithValue("@teslimtarihi", teslim);
                            komut.Parameters.AddWithValue("@iadetarihi", iade);
                            komut.ExecuteNonQuery();
                            SqlCommand komut2 = new SqlCommand("update uye set okunankitapsayisi=okunankitapsayisi+'"+int.Parse(dataGridView1.Rows[i].Cells["kitapsayisi"].Value.ToString())+"'where tc='"+txtTcAra+"' ",baglanti);
                            komut2.ExecuteNonQuery();
                            SqlCommand komut3 = new SqlCommand(
  "update kitap set stoksayisi = stoksayisi - @kitapsayisi where barkodno=@barkodno",
  baglanti);

                            komut3.Parameters.AddWithValue("@kitapsayisi",
                            int.Parse(dataGridView1.Rows[i].Cells["kitapsayisi"].Value.ToString()));

                            komut3.Parameters.AddWithValue("@barkodno",
                            dataGridView1.Rows[i].Cells["barkodno"].Value.ToString());

                            komut3.ExecuteNonQuery();


                            baglanti.Close();

                        }
                        baglanti.Open();
                        SqlCommand komut4 = new SqlCommand("delete from sepet", baglanti);
                        komut4.ExecuteNonQuery();
                        baglanti.Close();
                        MessageBox.Show("kitap(lar) emanet edildi");
                        daset.Tables["sepet"].Clear();
                        sepetlistele();
                        txtTcAra.Text = "";
                        lblKitapSayi.Text = "";
                        kitapsayisi();
                        lblKayitliKitap.Text = "";
                        //komut satırları
                    }
                    else
                    {
                        MessageBox.Show("Önce üye ismi seçmeniz gerekir!!!","Uyarı");
                    }
                   
                }
                else
                {
                    MessageBox.Show("Emanet kitap sayısı 3'ten fazla olamaz!!!","Uyarı");
                }


            }
            else
            {
                MessageBox.Show("Önce sepete kitap eklenmelidir!!!","Uyarı");
            }



           
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtBarkodNo.Text == "" ||
      txtKitapAdi.Text == "" ||
      txtYazar.Text == "" ||
      txtYayinevi.Text == "" ||
      txtSayfaSayisi.Text == "" ||
      txtKitapSayisi.Text == "")
            {
                MessageBox.Show("Boş alan bırakılamaz!", "Uyarı");
                return;
            }

            baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "insert into sepet(barkodno,kitapadi,yazar,yayinevi,sayfasayisi,kitapsayisi,teslimtarihi,iadetarihi) " +
                "values(@barkodno,@kitapadi,@yazar,@yayinevi,@sayfasayisi,@kitapsayisi,@teslimtarihi,@iadetarihi)",
                baglanti);

            komut.Parameters.AddWithValue("@barkodno", txtBarkodNo.Text);
            komut.Parameters.AddWithValue("@kitapadi", txtKitapAdi.Text);
            komut.Parameters.AddWithValue("@yazar", txtYazar.Text);
            komut.Parameters.AddWithValue("@yayinevi", txtYayinevi.Text);
            komut.Parameters.AddWithValue("@sayfasayisi", txtSayfaSayisi.Text);
            komut.Parameters.AddWithValue("@kitapsayisi", int.Parse(txtKitapSayisi.Text));
            komut.Parameters.AddWithValue("@teslimtarihi", dateTimePicker1.Text);
            komut.Parameters.AddWithValue("@iadetarihi", dateTimePicker2.Text);

            komut.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Kitap(lar) sepete eklendi", "Ekleme İşlemi");

            daset.Tables["sepet"].Clear();
            sepetlistele();
            kitapsayisi();

            foreach (Control item in grpKitapBilgi.Controls)
            {
                if (item is TextBox)
                {
                    if (item != txtKitapSayisi)
                    {
                        item.Text = "";
                    }
                }
            }
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void txtTcAra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("TC kimlik numarası sadece rakamlardan oluşmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (txtTcAra.Text.Length >= 11 && e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("TC kimlik numarası 11 haneli olmalıdır!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void txtBarkodNo_KeyPress(object sender, KeyPressEventArgs e)
        {
          
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;

                MessageBox.Show("Barkod numarası sadece rakamlardan oluşmalıdır.");
            }
        }

        private void txtKitapSayisi_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
    
}
