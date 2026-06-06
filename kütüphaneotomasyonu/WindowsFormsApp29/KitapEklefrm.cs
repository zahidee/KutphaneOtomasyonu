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
    public partial class KitapEklefrm : Form
    {
        public KitapEklefrm()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=KütüphaneOtomasyonu;Integrated Security=True");
        private void KitapEklefrm_Load(object sender, EventArgs e)
        {
            // FORM
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);

            // TEXTBOXLAR
            txtBarkodNo.BorderStyle = BorderStyle.FixedSingle;
            txtKitapAdi.BorderStyle = BorderStyle.FixedSingle;
            txtYazar.BorderStyle = BorderStyle.FixedSingle;
            txtYayinevi.BorderStyle = BorderStyle.FixedSingle;
            txtSayfaSayisi.BorderStyle = BorderStyle.FixedSingle;
            txtStokSayisi.BorderStyle = BorderStyle.FixedSingle;
            txtRafNo.BorderStyle = BorderStyle.FixedSingle;
            txtAciklama.BorderStyle = BorderStyle.FixedSingle;

            // COMBOBOX
            comboTuru.FlatStyle = FlatStyle.Flat;

            // EKLE BUTONU
            btnEkle.BackColor = Color.CadetBlue;
            btnEkle.ForeColor = Color.White;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.FlatAppearance.BorderSize = 0;

            // İPTAL BUTONU
            btnİptal.BackColor = Color.Gainsboro;
            btnİptal.ForeColor = Color.Black;
            btnİptal.FlatStyle = FlatStyle.Flat;
            btnİptal.FlatAppearance.BorderSize = 0;
        }

        private void btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEkle_Click(object sender, EventArgs e)
       {
            if (txtBarkodNo.Text == "" ||
                txtKitapAdi.Text == "" ||
                txtYazar.Text == "" ||
                txtYayinevi.Text == "" ||
                txtSayfaSayisi.Text == "" ||
                comboTuru.Text == "" ||
                txtStokSayisi.Text == "" ||
                txtRafNo.Text == "" ||
                txtAciklama.Text == "")
            {
                MessageBox.Show("Tüm alanları doldurmak zorunludur!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                "insert into kitap(barkodno,kitapadi,yazar,yayinevi,sayfasayisi,turu,stoksayisi,rafno,aciklama,kayittarihi) " +
                "values(@barkodno,@kitapadi,@yazar,@yayinevi,@sayfasayisi,@turu,@stoksayisi,@rafno,@aciklama,@kayittarihi)",
                baglanti);

                komut.Parameters.AddWithValue("@barkodno", txtBarkodNo.Text);
                komut.Parameters.AddWithValue("@kitapadi", txtKitapAdi.Text);
                komut.Parameters.AddWithValue("@yazar", txtYazar.Text);
                komut.Parameters.AddWithValue("@yayinevi", txtYayinevi.Text);
                komut.Parameters.AddWithValue("@sayfasayisi", txtSayfaSayisi.Text);
                komut.Parameters.AddWithValue("@turu", comboTuru.Text);
                komut.Parameters.AddWithValue("@stoksayisi", txtStokSayisi.Text);
                komut.Parameters.AddWithValue("@rafno", txtRafNo.Text);
                komut.Parameters.AddWithValue("@aciklama", txtAciklama.Text);
                komut.Parameters.AddWithValue("@kayittarihi", DateTime.Now);

                komut.ExecuteNonQuery();

                MessageBox.Show("Kitap kaydı yapıldı",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                foreach (Control item in Controls)
                {
                    if (item is TextBox)
                    {
                        item.Text = "";
                    }
                }

                comboTuru.Text = "";
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata oluştu: " + hata.Message);
            }
            finally
            {
                baglanti.Close();
            }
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
    }
    }
    
    


    
