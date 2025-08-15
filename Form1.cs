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

namespace otobüs_bilet_otomasyonu_Simay_Gür_20232452014
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Girisbtn.Enabled = false;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            kayitOl form = new kayitOl(); // Açılacak yeni form
            form.Show();                  // Yeni formu göster
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            
                string email = txtGirisEmail.Text.Trim();
                string sifre = txtGirisSifre.Text;

                // 1. E-posta formatı geçerli mi?
                if (!email.Contains('@') || (!email.EndsWith(".com") && !email.EndsWith(".net") && !email.EndsWith(".org")))
                {
                    MessageBox.Show("Lütfen geçerli bir e-posta adresi girin.", "Geçersiz E-mail", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
           

            // 2. E-posta veritabanında var mı?
            using (SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=Otomasyon;Trusted_Connection=True;")) 
                {
                    con.Open();

                    SqlCommand kontrolEmail = new SqlCommand("SELECT COUNT(*) FROM Kullanicilar WHERE E_mail = @e", con);
                    kontrolEmail.Parameters.AddWithValue("@e", email);

                    int emailVarMi = (int)kontrolEmail.ExecuteScalar();

                    if (emailVarMi == 0)
                    {
                        MessageBox.Show("Bu e-posta adresiyle kayıtlı bir kullanıcı bulunamadı.", "E-mail Hatalı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtGirisEmail.Clear();
                        txtGirisSifre.Clear();
                        txtGirisEmail.Focus();
                        return;
                    }

                    // 3. E-posta doğru, şifre de doğru mu?
                    SqlCommand kontrolSifre = new SqlCommand("SELECT COUNT(*) FROM Kullanicilar WHERE E_mail = @e AND Sifre = @s", con);
                    kontrolSifre.Parameters.AddWithValue("@e", email);
                    kontrolSifre.Parameters.AddWithValue("@s", sifre);

                    int girisBasariliMi = (int)kontrolSifre.ExecuteScalar();

                    if (girisBasariliMi > 0)
                    {
                        MessageBox.Show("Giriş başarılı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Form2 form = new Form2(); // Kullanıcı ana ekranı
                        form.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Şifre hatalı. Lütfen tekrar deneyin.", "Hatalı Şifre", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtGirisSifre.Clear();
                        txtGirisSifre.Focus();
                    
                }
            }


            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            GirisButonuKontrol();
        }
        private void GirisButonuKontrol()
        {
            Girisbtn.Enabled =
                !string.IsNullOrWhiteSpace(txtGirisEmail.Text) &&
                !string.IsNullOrWhiteSpace(txtGirisSifre.Text);
        }

        private void txtGirisSifre_TextChanged(object sender, EventArgs e)
        {
            GirisButonuKontrol();
        }
    }
    }

