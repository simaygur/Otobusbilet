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
    public partial class FirmaPanel : Form
    {
        public int FirmaID { get; set; }


        public FirmaPanel()
        {
            InitializeComponent();
        }

        private void FirmaPanel_Load(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
                SqlConnection con = new SqlConnection("Server=.;Database=BiletOtomasyon;Trusted_Connection=True;");
                SqlCommand cmd = new SqlCommand("INSERT INTO Seferler (FirmaID, Nerden, Nereye, Tarih, Saat, Fiyat, OtobusId) " +
                                                "VALUES (@f, @n, @v, @t, @s, @p, @o)", con);

                cmd.Parameters.AddWithValue("@f", FirmaID);  // FirmaID buradan geliyor (gizli ama taşındı ✅)
                cmd.Parameters.AddWithValue("@n", cmbNereden.Text);
                cmd.Parameters.AddWithValue("@v", cmbNereye.Text);
                cmd.Parameters.AddWithValue("@t", dtpTarih.Value.Date);
                cmd.Parameters.AddWithValue("@s", dtpSaat.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@p", Convert.ToDecimal(txtFiyat.Text));
                cmd.Parameters.AddWithValue("@o", Convert.ToInt32(txtOtobusID.Text));

                con.Open();
                int sonuc = cmd.ExecuteNonQuery();
                con.Close();

                if (sonuc > 0)
                {
                    MessageBox.Show("Sefer başarıyla eklendi!");
                }
                else
                {
                    MessageBox.Show("Sefer eklenirken hata oluştu!");
                }
            

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
