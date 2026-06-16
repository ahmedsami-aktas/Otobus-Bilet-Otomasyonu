using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OtobusBiletProjesi
{
    public partial class Form2 : Form
    {
        int gelenKoltuk, gelenSefer;
        Form1 anaForm;

        public Form2(int koltukNo, int seferID, Form1 parametreForm1)
        {
            InitializeComponent();
            gelenKoltuk = koltukNo;
            gelenSefer = seferID;
            anaForm = parametreForm1;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            txtKoltukNo.Text = gelenKoltuk.ToString();
            rdbErkek.Checked = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAdSoyad.Text) || txtTC.Text.Length != 11)
            {
                MessageBox.Show("Eksik veya hatalı bilgi girdiniz!");
                return;
            }

            string cinsiyet = rdbErkek.Checked ? "Bay" : "Bayan";

            BiletIslemleri biletNesnesi = new BiletIslemleri();
            bool sonuc = biletNesnesi.BiletKaydet(txtAdSoyad.Text, txtTC.Text, cinsiyet, gelenSefer, gelenKoltuk);

            if (sonuc == true)
            {
                MessageBox.Show("Kayıt Başarılı!");
                anaForm.BiletleriVeKoltuklariYukle();
                this.Close();
            }
        }
    }
}
