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
    public partial class Form8 : Form
    {
        public int FirmaID { get; set; }
        public Form8()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            SeferleriYukle();
            // TODO: This line of code loads data into the 'otomasyonDataSet.Seferler' table. You can move, or remove it, as needed.
            this.seferlerTableAdapter.Fill(this.otomasyonDataSet.Seferler);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nereden = cmbNereden.Text;
            string nereye = cmbNereye.Text;
            DateTime tarih = dtpTarih.Value.Date;
            TimeSpan saat = dtpSaat.Value.TimeOfDay; // ⬅ saat sadece saat-dakika saniye olacak
            decimal fiyat = Convert.ToDecimal(txtFiyat.Text);

            using (SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=Otomasyon;Trusted_Connection=True;"))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Seferler (Nerden, Nereye, Gidis_tarihi, Saat, Fiyat) VALUES (@n1, @n2, @t, @s, @f)", con);
                cmd.Parameters.AddWithValue("@n1", nereden);
                cmd.Parameters.AddWithValue("@n2", nereye);
                cmd.Parameters.AddWithValue("@t", tarih);
                cmd.Parameters.AddWithValue("@s", saat);
                cmd.Parameters.AddWithValue("@f", fiyat);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Sefer eklendi.");
            SeferleriYukle();
        }

            private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int seferID = Convert.ToInt32(txtSeferID.Text);
            string nereden = cmbNereden.Text;
            string nereye = cmbNereye.Text;
            DateTime tarih = dtpTarih.Value.Date;
            TimeSpan saat = dtpSaat.Value.TimeOfDay;
            decimal fiyat = Convert.ToDecimal(txtFiyat.Text);

            using (SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=Otomasyon;Trusted_Connection=True;"))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Seferler SET Nerden=@n1, Nereye=@n2, Gidis_tarihi=@t, Saat=@s, Fiyat=@f WHERE Id=@id", con);
                cmd.Parameters.AddWithValue("@n1", nereden);
                cmd.Parameters.AddWithValue("@n2", nereye);
                cmd.Parameters.AddWithValue("@t", tarih);
                cmd.Parameters.AddWithValue("@s", saat);
                cmd.Parameters.AddWithValue("@f", fiyat);
                cmd.Parameters.AddWithValue("@id", seferID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Sefer başarıyla güncellendi!");
            SeferleriYukle(); // tabloyu yenile
        
    }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSeferID.Text))
            {
                MessageBox.Show("Lütfen silinecek bir sefer seçin.");
                return;
            }

            int seferID = Convert.ToInt32(txtSeferID.Text);

            DialogResult dr = MessageBox.Show("Seferi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=Otomasyon;Trusted_Connection=True;"))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Seferler WHERE Id=@id", con);
                    cmd.Parameters.AddWithValue("@id", seferID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sefer silindi.");
                SeferleriYukle();
            }
        }
        private void SeferleriYukle()
        {
            using (SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=Otomasyon;Trusted_Connection=True;"))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Nerden, Nereye, Gidis_tarihi, Saat, Fiyat FROM Seferler", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSeferler.DataSource = dt;

                if (dgvSeferler.Columns.Contains("Id"))
                    dgvSeferler.Columns["Id"].Visible = false;
            }
        }

        private void dgvSeferler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        private void dgvSeferler_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvSeferler.Rows[e.RowIndex];

                    // Id
                    txtSeferID.Text = row.Cells[0].Value?.ToString();

                    // Nereden - Nereye
                    cmbNereden.Text = row.Cells[1].Value?.ToString();
                    cmbNereye.Text = row.Cells[2].Value?.ToString();

                    // Gidiş Tarihi (Index 4)
                    if (DateTime.TryParse(row.Cells[3].Value?.ToString(), out DateTime gidis))
                        dtpTarih.Value = gidis;
                    else
                        dtpTarih.Value = DateTime.Today;

                    // Saat (Index 7)
                    if (DateTime.TryParse(row.Cells[5].Value?.ToString(), out DateTime saatVerisi))
                        dtpSaat.Value = DateTime.Today.Add(saatVerisi.TimeOfDay);
                    else
                        dtpSaat.Value = DateTime.Now;

                    // Fiyat (Index 6)
                    if (decimal.TryParse(row.Cells[4].Value?.ToString(), out decimal fiyat))
                        txtFiyat.Text = fiyat.ToString("0.00");
                    else
                        txtFiyat.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Veri Aktarma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dtpSaat_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbNereye_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtFiyat_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFiyat_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Sayı, backspace ve virgül ya da nokta kontrolü
            TextBox txt = sender as TextBox;

            // Eğer sayı, backspace, virgül veya nokta değilse girişe izin verme
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
                MessageBox.Show("Lütfen sadece rakam giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Eğer kullanıcı birden fazla virgül/nokta girmeye çalışıyorsa
            if ((e.KeyChar == '.' || e.KeyChar == ',') && txt.Text.Contains(e.KeyChar.ToString()))
            {
                e.Handled = true;
                MessageBox.Show("Lütfen yalnızca bir adet ondalık işareti (virgül veya nokta) kullanınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
