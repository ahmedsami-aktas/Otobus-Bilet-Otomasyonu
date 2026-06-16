using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OtobusBiletProjesi
{
    internal class BiletIslemleri
    {
        private string baglantiCumlesi = "Server=localhost;Database=OtobusBiletDB;Uid=root;Pwd=;";

        private MySqlConnection BaglantiAl()
        {
            return new MySqlConnection(baglantiCumlesi);
        }

        public bool BiletKaydet(string adSoyad, string tcNo, string cinsiyet, int seferID, int koltukNo)
        {
            using (MySqlConnection baglanti = BaglantiAl())
            {
                try
                {
                    baglanti.Open();

                    string yolcuSorgu = "INSERT INTO Yolcular (AdSoyad, TCNo, Cinsiyet) VALUES (@ad, @tc, @cin)";
                    MySqlCommand yolcuKomut = new MySqlCommand(yolcuSorgu, baglanti);
                    yolcuKomut.Parameters.AddWithValue("@ad", adSoyad);
                    yolcuKomut.Parameters.AddWithValue("@tc", tcNo);
                    yolcuKomut.Parameters.AddWithValue("@cin", cinsiyet);
                    yolcuKomut.ExecuteNonQuery();

                    yolcuKomut.CommandText = "SELECT LAST_INSERT_ID()";
                    int sonYolcuID = Convert.ToInt32(yolcuKomut.ExecuteScalar());

                    string biletSorgu = "INSERT INTO Biletler (SeferID, YolcuID, KoltukNo) VALUES (@seferID, @yolcuID, @koltukNo)";
                    MySqlCommand biletKomut = new MySqlCommand(biletSorgu, baglanti);
                    biletKomut.Parameters.AddWithValue("@seferID", seferID);
                    biletKomut.Parameters.AddWithValue("@yolcuID", sonYolcuID);
                    biletKomut.Parameters.AddWithValue("@koltukNo", koltukNo);
                    biletKomut.ExecuteNonQuery();

                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Sınıf Hatası: " + ex.Message);
                    return false;
                }
            }
        }
    }
}
