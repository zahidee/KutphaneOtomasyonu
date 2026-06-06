using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp29
{
    public partial class Anasafyafrm : Form
    {
        public Anasafyafrm()
        {
            InitializeComponent();
        }

        private void btnUyeEkle_Click(object sender, EventArgs e)
        {
            UyeEklefrm uyeekle = new UyeEklefrm();
            uyeekle.ShowDialog();
        }

        private void btnUyeListele_Click(object sender, EventArgs e)
        {
            UyeListelemefrm uyeliste = new UyeListelemefrm();
            uyeliste.ShowDialog();
        }

        private void btnKitapEkle_Click(object sender, EventArgs e)
        {
            KitapEklefrm kitapekle = new KitapEklefrm();
            kitapekle.ShowDialog();
        }

        private void btnKitapListele_Click(object sender, EventArgs e)
        {
            KitapListelefrm kitaplistele = new KitapListelefrm();
            kitaplistele.ShowDialog();
        }

        private void btnEmanetVer_Click(object sender, EventArgs e)
        {
            EmanetKitapVerfrm emanetkitapver = new EmanetKitapVerfrm();
            emanetkitapver.ShowDialog();
        }

        private void Anasafyafrm_Load(object sender, EventArgs e)
        {
            // FORM
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9);

            // GROUPBOX TASARIMI


            GroupBox[] grouplar =
            {
    groupBox1,
    groupBox2,
    groupBox3,
    groupBox4
};

            foreach (GroupBox grp in grouplar)
            {
                foreach (Control c in grp.Controls)
                {
                    if (c is Button btn)
                    {
                        btn.BackColor = Color.CadetBlue;
                        btn.ForeColor = Color.White;

                        btn.FlatStyle = FlatStyle.Flat;
                        btn.FlatAppearance.BorderSize = 0;

                        btn.FlatAppearance.MouseOverBackColor = Color.CadetBlue;
                        btn.FlatAppearance.MouseDownBackColor = Color.Teal;
                    }
                }
            }


            // TÜM BUTONLAR


            Button[] butonlar =
            {
    btnUyeEkle,
    btnUyeListele,
    btnKitapEkle,
    btnKitapListele,
    btnEmanetVer,
    btnEmanetListele,
    btnEmanetİade,
    btnSıralama,
    btnGrafik,
};

            foreach (Button btn in butonlar)
            {
                btn.BackColor = Color.CadetBlue;
                btn.ForeColor = Color.White;

                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;

                btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                btn.Height = 50;
                btn.Width = 360;

                btn.Cursor = Cursors.Hand;
            }

        }
      

        private void btnEmanetİade_Click(object sender, EventArgs e)
        {
            EmanetKitapİadefrm iade = new EmanetKitapİadefrm();
            iade.ShowDialog();
        }

        private void btnEmanetListele_Click(object sender, EventArgs e)
        {
            EmanetKitapListelefrm listele = new EmanetKitapListelefrm();
            listele.ShowDialog();
        }

        private void btnSıralama_Click(object sender, EventArgs e)
        {
            Sıralamafrm sırala = new Sıralamafrm();
            sırala.ShowDialog();
        }

        private void btnGrafik_Click(object sender, EventArgs e)
        {
            Grafikfrm grafik = new Grafikfrm();
            grafik.ShowDialog();
        }
    }
}

