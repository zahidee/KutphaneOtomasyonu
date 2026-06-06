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
    public partial class UyeListelemefrm : Form
    {
        public UyeListelemefrm()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtTc.Text = dataGridView1.CurrentRow.Cells["tc"].Value.ToString();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=KütüphaneOtomasyonu;Integrated Security=True");
        private void txtTc_TextChanged(object sender, EventArgs e)
        {

        }
        DataSet daset = new DataSet();
        private void txtAraTc_TextChanged(object sender, EventArgs e)
        {
            daset.Tables["uye"].Clear();
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select *from uye where tc like'%" + txtAraTc.Text + "%'", baglanti);
            adtr.Fill(daset, "uye");
            dataGridView1.DataSource = daset.Tables["uye"];
            baglanti.Close();
        }

        private void btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();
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
                    "delete from uye where tc=@tc", baglanti);

                komut.Parameters.AddWithValue("@tc",
                    dataGridView1.CurrentRow.Cells["tc"].Value.ToString());

                komut.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Silme işlemi gerçekleşti");

                daset.Tables["uye"].Clear();
                uyelistele();

                foreach (Control item in Controls)
                {
                    if (item is TextBox)
                    {
                        item.Text = "";
                    }
                }
            }
        }

        private void uyelistele()
        {
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select *from uye", baglanti);
            adtr.Fill(daset, "uye");
            dataGridView1.DataSource = daset.Tables["uye"];
            baglanti.Close();
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["tc"].HeaderText = "TC No";
                dataGridView1.Columns["adsoyad"].HeaderText = "Ad Soyad";
                dataGridView1.Columns["yas"].HeaderText = "Yaş";
                dataGridView1.Columns["cinsiyet"].HeaderText = "Cinsiyet";
                dataGridView1.Columns["telefon"].HeaderText = "Telefon";
                dataGridView1.Columns["adres"].HeaderText = "Adres";
                dataGridView1.Columns["email"].HeaderText = "E-Mail";
                dataGridView1.Columns["okunankitapsayisi"].HeaderText = "Okunan Kitap Sayısı";
            }
        }

        private void UyeListelemefrm_Load(object sender, EventArgs e)
        {

            // FORM
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9); // küçültüldü (10 → 9)

            // HEADER 
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.SlateGray;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);



            // TEXTBOXLAR 
            txtTc.Height = 22;
            txtAdSoyad.Height = 22;
            txtYas.Height = 22;
            txtTelefon.Height = 22;
            txtEmail.Height = 22;
            txtOkunanKitapSayisi.Height = 22;

            txtAdres.Multiline = true;
            txtAdres.Height = 50;

            // COMBOBOX
            comboCinsiyet.Height = 22;
            comboCinsiyet.FlatStyle = FlatStyle.Flat;

            // TC ARA (ÜSTTE)
            txtAraTc.Width = 150;
            txtAraTc.Height = 22;
            txtAraTc.BorderStyle = BorderStyle.FixedSingle;

            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.BackgroundColor = Color.White;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowTemplate.Height = 28;

            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.BackgroundColor = Color.White;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dataGridView1.RowTemplate.Height = 30;

            // SCROLL AÇIK
            dataGridView1.ScrollBars = ScrollBars.Both;

            // SEÇİM DAHA DÜZENLİ
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;

          

            uyelistele();
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            // SÜTUN GENİŞLİKLERİ
            dataGridView1.Columns["tc"].Width = 120;
            dataGridView1.Columns["adsoyad"].Width = 160;
            dataGridView1.Columns["yas"].Width = 60;
            dataGridView1.Columns["telefon"].Width = 130;
            dataGridView1.Columns["email"].Width = 180;
            dataGridView1.Columns["cinsiyet"].Width = 80;
            dataGridView1.Columns["adres"].Width = 200;
            dataGridView1.Columns["okunanKitapSayisi"].Width = 120;

            // BAŞLIKLAR
            dataGridView1.Columns["tc"].HeaderText = "TC Kimlik No";
            dataGridView1.Columns["adsoyad"].HeaderText = "Ad Soyad";
            dataGridView1.Columns["yas"].HeaderText = "Yaş";
            dataGridView1.Columns["telefon"].HeaderText = "Telefon";
            dataGridView1.Columns["email"].HeaderText = "E-Mail";
            dataGridView1.Columns["cinsiyet"].HeaderText = "Cinsiyet";
            dataGridView1.Columns["adres"].HeaderText = "Adres";
            dataGridView1.Columns["okunanKitapSayisi"].HeaderText = "Okunan Kitap Sayısı";
            //SEÇİLİ SATIR
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.SlateGray;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            {

                if (txtTc.Text.Trim().Length != 11)
                {
                    MessageBox.Show("TC Kimlik numarası tam olarak 11 hane olmalıdır!", "Eksik Bilgi",
                                     MessageBoxButtons.OK, MessageBoxIcon.Error);

                    txtTc.Focus();
                    return;
                }

                MessageBox.Show("Kayıt yapılıyor...");
            }
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update uye set adsoyad=@adsoyad,yas=@yas,cinsiyet=@cinsiyet,telefon=@telefon,adres=@adres,email=@email,okunankitapsayisi=@okunankitapsayisi where tc=@tc", baglanti);
            komut.Parameters.AddWithValue("@tc", txtTc.Text);
            komut.Parameters.AddWithValue("@adsoyad", txtAdSoyad.Text);
            komut.Parameters.AddWithValue("@yas", txtYas.Text);
            komut.Parameters.AddWithValue("@cinsiyet", comboCinsiyet.Text);
            komut.Parameters.AddWithValue("@telefon", txtTelefon.Text);
            komut.Parameters.AddWithValue("@adres", txtAdres.Text);
            komut.Parameters.AddWithValue("@email", txtEmail.Text);
            komut.Parameters.AddWithValue("@okunankitapsayisi", int.Parse(txtOkunanKitapSayisi.Text));
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Güncelleme işlemi gerçekleşti");
            daset.Tables["uye"].Clear();
            uyelistele();
            foreach (Control item in Controls)
            {
                if (item is TextBox)
                {
                    item.Text = "";
                }
            }
        }

        private void txtTc_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("TC kimlik numarası sadece rakamlardan oluşmalıdır!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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

        private void txtAdSoyad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;

                MessageBox.Show("Ad Soyad alanına rakam girilemez!", "Hata",
                                 MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void txtTelefon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("Telefon numarası sadece rakamlardan oluşmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtTc_TextChanged1(object sender, EventArgs e)
        {
            if (txtTc.Text.Length == 11)
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                "select * from uye where tc=@tc",
                baglanti);

                komut.Parameters.AddWithValue("@tc", txtTc.Text);

                SqlDataReader read = komut.ExecuteReader();

                if (read.Read())
                {
                    txtAdSoyad.Text = read["adsoyad"].ToString();
                    txtYas.Text = read["yas"].ToString();
                    comboCinsiyet.Text = read["cinsiyet"].ToString();
                    txtTelefon.Text = read["telefon"].ToString();
                    txtAdres.Text = read["adres"].ToString();
                    txtEmail.Text = read["email"].ToString();
                }

                read.Close();
                baglanti.Close();
            
        }
    }

        private void txtTc_TextChanged_1(object sender, EventArgs e)
        {
         
            if (txtTc.Text.Length == 11)
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                "select * from uye where tc=@tc",
                baglanti);

                komut.Parameters.AddWithValue("@tc", txtTc.Text);

                SqlDataReader read = komut.ExecuteReader();

                if (read.Read())
                {
                    txtAdSoyad.Text = read["adsoyad"].ToString();
                    txtYas.Text = read["yas"].ToString();
                    comboCinsiyet.Text = read["cinsiyet"].ToString();
                    txtTelefon.Text = read["telefon"].ToString();
                    txtAdres.Text = read["adres"].ToString();
                    txtEmail.Text = read["email"].ToString();
                }

                read.Close();
                baglanti.Close();
            }
        }

        private void txtAraTc_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("TC kimlik numarası sadece rakamlardan oluşmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (txtAraTc.Text.Length >= 11 && e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("TC kimlik numarası 11 haneli olmalıdır!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
    }



