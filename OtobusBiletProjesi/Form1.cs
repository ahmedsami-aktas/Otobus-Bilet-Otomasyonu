using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MySql.Data;

namespace OtobusBiletProjesi
{
    public partial class Form1 : Form
    {
        string baglantiCumlesi = "Server=localhost;Database=OtobusBiletDB;Uid=root;Pwd=;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SeferleriGetir();
            BiletleriVeKoltuklariYukle();
        }

        public void SeferleriGetir()
        {
            cmbSeferler.Items.Clear();
            using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
            {
                string sorgu = "SELECT SeferID, KalkisVaris, Saat FROM Seferler";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                try
                {
                    baglanti.Open();
                    MySqlDataReader okuyucu = komut.ExecuteReader();
                    while (okuyucu.Read())
                    {
                        cmbSeferler.Items.Add($"{okuyucu["SeferID"]} - {okuyucu["KalkisVaris"]} ({okuyucu["Saat"]})");
                    }
                    if (cmbSeferler.Items.Count > 0) cmbSeferler.SelectedIndex = 0;
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
        }

        public void BiletleriVeKoltuklariYukle()
        {
            listBoxBiletler.Items.Clear();
            foreach (Control ctrl in groupBoxKoltuklar.Controls)
            {
                if (ctrl is Button) { ctrl.BackColor = SystemColors.Control; ctrl.ForeColor = Color.Black; }
            }

            using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
            {
                string sorgu = "SELECT Biletler.KoltukNo, Yolcular.AdSoyad, Yolcular.Cinsiyet FROM Biletler " +
                               "INNER JOIN Yolcular ON Biletler.YolcuID = Yolcular.YolcuID";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                try
                {
                    baglanti.Open();
                    MySqlDataReader okuyucu = komut.ExecuteReader();
                    while (okuyucu.Read())
                    {
                        string koltukNoStr = okuyucu["KoltukNo"].ToString();
                        listBoxBiletler.Items.Add($"Koltuk {koltukNoStr}: {okuyucu["AdSoyad"]}");

                        foreach (Control ctrl in groupBoxKoltuklar.Controls)
                        {
                            if (ctrl is Button && ctrl.Text == koltukNoStr)
                            {
                                ctrl.BackColor = (okuyucu["Cinsiyet"].ToString() == "Bay") ? Color.Blue : Color.Red;
                                ctrl.ForeColor = Color.White;
                            }
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
        }

        private void Koltuk_Click(object sender, EventArgs e)
        {
            Button tiklanan = (Button)sender;
            if (tiklanan.BackColor == Color.Red || tiklanan.BackColor == Color.Blue)
            {
                MessageBox.Show("Bu koltuk dolu!");
                return;
            }

            int koltukNo = Convert.ToInt32(tiklanan.Text);
            int seferID = Convert.ToInt32(cmbSeferler.SelectedItem.ToString().Split('-')[0].Trim());

            Form2 kayitFormu = new Form2(koltukNo, seferID, this);
            kayitFormu.ShowDialog();
        }
    }
}
