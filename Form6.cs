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

namespace otobüs_bilet_otomasyonu_Simay_Gür_20232452014
{
    public partial class Form6 : Form
    {
        private int secilenKoltukNo = -1;
        private int aktifSeferID = -1;
        private string secilenCinsiyet = "";
        public string Nereden { get; set; }
        public string Nereye { get; set; }
        public DateTime Tarih { get; set; }
        public Form6()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (secilenKoltukNo == -1 || aktifSeferID == -1 || string.IsNullOrEmpty(secilenCinsiyet))
            {
                MessageBox.Show("Lütfen koltuk seçin ve cinsiyet belirtin.");
                return;
            }

            int kullaniciId = 1; // Şimdilik sabit, sonra giriş yapan kişiye bağlanabilir

            using (SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=Otomasyon;Trusted_Connection=True;"))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO bilet (KullaniciId, SeferId, KoltukId, Satin_alma_tarihi, Cinsiyet) VALUES (@kullanici, @sefer, @koltuk, @tarih, @cinsiyet)", con);
                cmd.Parameters.AddWithValue("@kullanici", kullaniciId);
                cmd.Parameters.AddWithValue("@sefer", aktifSeferID);
                cmd.Parameters.AddWithValue("@koltuk", secilenKoltukNo);
                cmd.Parameters.AddWithValue("@tarih", DateTime.Now);
                cmd.Parameters.AddWithValue("@cinsiyet", secilenCinsiyet);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show($"Ödeme tamamlandı! Koltuk: {secilenKoltukNo}, Cinsiyet: {secilenCinsiyet}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            KoltuklariGuncelle(aktifSeferID);
            secilenKoltukNo = -1;
            secilenCinsiyet = "";
        }
        private bool KoltukDoluMu(int seferID, int koltukNo)
        {
            using (SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=Otomasyon;Trusted_Connection=True;"))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM bilet WHERE SeferId=@s AND KoltukId=@k", con);
                cmd.Parameters.AddWithValue("@s", seferID);
                cmd.Parameters.AddWithValue("@k", koltukNo);
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private string GetKoltukCinsiyet(int seferID, int koltukNo)
        {
            using (SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=Otomasyon;Trusted_Connection=True;"))
            {
                SqlCommand cmd = new SqlCommand("SELECT Cinsiyet FROM bilet WHERE SeferId=@s AND KoltukId=@k", con);
                cmd.Parameters.AddWithValue("@s", seferID);
                cmd.Parameters.AddWithValue("@k", koltukNo);
                con.Open();
                string cinsiyet = cmd.ExecuteScalar()?.ToString();
                return cinsiyet == "Kadın" ? "K" : "E";
            }
        }
        private void KoltukSec_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            secilenKoltukNo = (int)btn.Tag; // Artık hata vermez

            if (radioKadin.Checked)
                secilenCinsiyet = "Kadın";
            else if (radioErkek.Checked)
                secilenCinsiyet = "Erkek";
            else
            {
                MessageBox.Show("Lütfen cinsiyet seçiniz.");
                return;
            }

            MessageBox.Show($"Koltuk {secilenKoltukNo} seçildi. ({secilenCinsiyet})");
        }

        private void KoltuklariGuncelle(int seferID)
        {

            foreach (Control ctrl in pnlKoltuklar.Controls)
            {
                if (ctrl is Button btn && btn.Name.StartsWith("btn"))
                {
                    if (int.TryParse(btn.Name.Replace("btn", ""), out int koltukNo))
                    {
                        btn.Tag = koltukNo; // Koltuk numarasını tag'e koy

                        if (KoltukDoluMu(seferID, koltukNo))
                        {
                            btn.BackColor = Color.Red;
                            btn.Enabled = false;
                            btn.Text = GetKoltukCinsiyet(seferID, koltukNo); // "K" ya da "E"
                        }
                        else
                        {
                            btn.BackColor = Color.Green;
                            btn.Enabled = true;
                            btn.Text = koltukNo.ToString();
                            btn.Click -= KoltukSec_Click;
                            btn.Click += KoltukSec_Click;
                        }
                    }
                }
            }

        }

        private void Form6_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=Otomasyon;Trusted_Connection=True;");
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Seferler WHERE Nerden = @n1 AND Nereye = @n2 AND Gidis_tarihi = @tarih", con);

            da.SelectCommand.Parameters.AddWithValue("@n1", Nereden);
            da.SelectCommand.Parameters.AddWithValue("@n2", Nereye);
            da.SelectCommand.Parameters.AddWithValue("@tarih", Tarih.Date);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvSeferler.DataSource = dt;
        }
            private void dgvSeferler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvSeferler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                aktifSeferID = Convert.ToInt32(dgvSeferler.Rows[e.RowIndex].Cells[0].Value);
                KoltuklariGuncelle(aktifSeferID);
            }
        }
        
        
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dgvSeferler_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int seferID = Convert.ToInt32(dgvSeferler.Rows[e.RowIndex].Cells[0].Value);
                KoltuklariGuncelle(seferID);
            }

        }
    }
}
