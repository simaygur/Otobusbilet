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
    public partial class Form4 : Form
    {
        


        public Form4()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            firmakayitol form = new firmakayitol(); // Açılacak yeni form
            form.Show();                  // Yeni formu göster
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=Otomasyon;Trusted_Connection=True;");
            SqlCommand cmd = new SqlCommand("SELECT Id FROM Firmalar WHERE KullaniciAd=@k AND Sifre=@s", con);

            cmd.Parameters.AddWithValue("@k", txtGirisKullaniciAd.Text.Trim());
            cmd.Parameters.AddWithValue("@s", txtGirisSifre.Text);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                int firmaID = Convert.ToInt32(dr["Id"]);

                Form8 frm = new Form8();
                frm.FirmaID = firmaID;
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı! Lütfen tekrar deneyin.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGirisSifre.Clear();
                txtGirisSifre.Focus();
            }

            con.Close();

           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            GirisButonuKontrol();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtGirisSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            Girisbtn.Enabled = false;
            
        }
        private void GirisButonuKontrol()
        {
            Girisbtn.Enabled =
                !string.IsNullOrWhiteSpace(txtGirisKullaniciAd.Text) &&
                !string.IsNullOrWhiteSpace(txtGirisSifre.Text);
        }
        private void txtGirisSifre_TextChanged(object sender, EventArgs e)
        {
            GirisButonuKontrol();
        }
    }
}
