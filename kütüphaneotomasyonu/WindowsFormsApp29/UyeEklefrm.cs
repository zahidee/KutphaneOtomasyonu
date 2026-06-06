using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp29
{
    public partial class UyeEklefrm : Form
    {
        public UyeEklefrm()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=KütüphaneOtomasyonu;Integrated Security=True");
        private void btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtTc.Text == "" ||
                txtAdSoyad.Text == "" ||
                txtYas.Text == "" ||
                txtTelefon.Text == "" ||
                txtAdres.Text == "" ||
                txtEmail.Text == "" ||
                comboCinsiyet.Text == "")
            {
                MessageBox.Show("Tüm alanları doldurmak zorunludur!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Geçerli bir email adresi girin!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEmail.Focus();
                return;
            }

            baglanti.Open();

            SqlCommand komut = new SqlCommand(
            "insert into uye(tc,adsoyad,yas,cinsiyet,telefon,adres,email,okunankitapsayisi) " +
            "values(@tc,@adsoyad,@yas,@cinsiyet,@telefon,@adres,@email,@okunankitapsayisi)",
            baglanti);

            komut.Parameters.AddWithValue("@tc", txtTc.Text);
            komut.Parameters.AddWithValue("@adsoyad", txtAdSoyad.Text);
            komut.Parameters.AddWithValue("@yas", txtYas.Text);
            komut.Parameters.AddWithValue("@cinsiyet", comboCinsiyet.Text);
            komut.Parameters.AddWithValue("@telefon", txtTelefon.Text);
            komut.Parameters.AddWithValue("@adres", txtAdres.Text);
            komut.Parameters.AddWithValue("@email", txtEmail.Text);
            komut.Parameters.AddWithValue("@okunankitapsayisi", txtOkunanKitapSayisi.Text);

            komut.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Üye kaydı yapıldı");

            foreach (Control item in Controls)
            {
                if (item is TextBox)
                {
                    item.Text = "";
                }
            }

            comboCinsiyet.Text = "";
        }


        private void txtTc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("TC kimlik numarası sadece rakamlardan oluşmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (txtTc.Text.Length >= 11 && e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("TC kimlik numarası 11 haneli olmalıdır!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

        }

        private void txtYas_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;

                MessageBox.Show("Yaş bilgisi sadece rakamlardan oluşmalıdır!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

        }

        private void txtAdSoyad_KeyPress(object sender, KeyPressEventArgs e)
        {


            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;

                MessageBox.Show("Ad Soyad alanına rakam girilemez!", "Hata",
                                 MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        private void txtTelefon_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("Telefon numarası sadece rakamlardan oluşmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
        }

        private void UyeEklefrm_Load(object sender, EventArgs e)
        {
            // FORM
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);

    

            // TEXTBOXLAR
            txtTc.BorderStyle = BorderStyle.FixedSingle;
            txtAdSoyad.BorderStyle = BorderStyle.FixedSingle;
            txtYas.BorderStyle = BorderStyle.FixedSingle;
            txtTelefon.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtAdres.BorderStyle = BorderStyle.FixedSingle;

            // COMBOBOX
            comboCinsiyet.FlatStyle = FlatStyle.Flat;

           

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
    }
}
