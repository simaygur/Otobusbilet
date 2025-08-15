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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace otobüs_bilet_otomasyonu_Simay_Gür_20232452014
{
    public partial class kayitOl : Form
    {
        public kayitOl()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
          
                SqlConnection con = new SqlConnection("Server=.\\SQLEXPRESS;Database=Otomasyon;Trusted_Connection=True;");
                SqlCommand cmd = new SqlCommand("INSERT INTO Kullanicilar (Ad, Soyad, E_mail, Adres, Adres_devamı, Il, Ilce, Posta_kodu, Telefon_no, Sifre) " +
                                                "VALUES (@Ad, @Soyad, @Email, @Adres, @AdresDevami, @Il, @Ilce, @PostaKodu, @TelefonNo, @Sifre)", con);

                cmd.Parameters.AddWithValue("@Ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Adres", txtAdres.Text);
                cmd.Parameters.AddWithValue("@AdresDevami", txtAdresDevami.Text);
                cmd.Parameters.AddWithValue("@Il", cmbIl.Text);
                cmd.Parameters.AddWithValue("@Ilce", cmbIlce.Text);
                cmd.Parameters.AddWithValue("@PostaKodu", txtPostaKodu.Text);
                cmd.Parameters.AddWithValue("@TelefonNo", txtTelefonNo.Text);
                cmd.Parameters.AddWithValue("@Sifre", txtSifre.Text);

                con.Open();
                int sonuc = cmd.ExecuteNonQuery();
                con.Close();

                if (sonuc > 0)
                {
                    MessageBox.Show("Kayıt başarılı!");
                }
                else
                {
                    MessageBox.Show("Kayıt başarısız!");
                }
            

            Form1 form = new Form1(); // Açılacak yeni form
            form.Show();                  // Yeni formu göster
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbIl.SelectedItem.ToString() == "İzmir")
            {
                cmbIlce.Items.Clear();
                cmbIlce.Items.Add("Aliağa");
                cmbIlce.Items.Add("Balçova");
                cmbIlce.Items.Add("Bayındır");
                cmbIlce.Items.Add("Bayraklı");
                cmbIlce.Items.Add("Bergama");
                cmbIlce.Items.Add("Beydağ");
                cmbIlce.Items.Add("Bornova");
                cmbIlce.Items.Add("Buca");
                cmbIlce.Items.Add("Çeşme");
                cmbIlce.Items.Add("Çiğli");
                cmbIlce.Items.Add("Dikili");
                cmbIlce.Items.Add("Foça");
                cmbIlce.Items.Add("Gaziemir");
                cmbIlce.Items.Add("Güzelbahçe");
                cmbIlce.Items.Add("Karabağlar");
                cmbIlce.Items.Add("Karaburun");
                cmbIlce.Items.Add("Karşıyaka");
                cmbIlce.Items.Add("Kemalpaşa");
                cmbIlce.Items.Add("Kınık");
                cmbIlce.Items.Add("Kiraz");
                cmbIlce.Items.Add("Konak");
                cmbIlce.Items.Add("Menderes");
                cmbIlce.Items.Add("Menemen");
                cmbIlce.Items.Add("Narlıdere");
                cmbIlce.Items.Add("Ödemiş");
                cmbIlce.Items.Add("Seferihisar");
                cmbIlce.Items.Add("Selçuk");
                cmbIlce.Items.Add("Tire");
                cmbIlce.Items.Add("Torbalı");
                cmbIlce.Items.Add("Urla");

            }
            else if(cmbIl.SelectedItem.ToString()=="Adana")
            {
                cmbIlce.Items.Clear();
                cmbIlce.Items.Add("Aladağ");
                cmbIlce.Items.Add("Ceyhan");
                cmbIlce.Items.Add("Çukurova");
                cmbIlce.Items.Add("Feke");
                cmbIlce.Items.Add("İmamoğlu");
                cmbIlce.Items.Add("Karaisalı");
                cmbIlce.Items.Add("Karataş");
                cmbIlce.Items.Add("Kozan");
                cmbIlce.Items.Add("Pozantı");
                cmbIlce.Items.Add("Saimbeyli");
                cmbIlce.Items.Add("Sarıçam");
                cmbIlce.Items.Add("Seyhan");
                cmbIlce.Items.Add("Tufanbeyli");
                cmbIlce.Items.Add("Yumurtalık");
                cmbIlce.Items.Add("Yüreğir");
            }
            else if (cmbIl.SelectedItem.ToString() == "Adıyaman")
            {
                cmbIlce.Items.Clear();
                cmbIlce.Items.Add("Besni");
                cmbIlce.Items.Add("Çelikhan");
                cmbIlce.Items.Add("Gerger");
                cmbIlce.Items.Add("Gölbaşı");
                cmbIlce.Items.Add("Kahta");
                cmbIlce.Items.Add("Merkez");
                cmbIlce.Items.Add("Samsat");
                cmbIlce.Items.Add("Sincik");
                cmbIlce.Items.Add("Tut");
            }
            else if (cmbIl.SelectedItem.ToString() == "Afyonkarahisar")
            {
                cmbIlce.Items.Clear(); 
                cmbIlce.Items.Add("Başmakçı");
                cmbIlce.Items.Add("Bayat");
                cmbIlce.Items.Add("Bolvadin");
                cmbIlce.Items.Add("Çay");
                cmbIlce.Items.Add("Çobanlar");
                cmbIlce.Items.Add("Dazkırı");
                cmbIlce.Items.Add("Dinar");
                cmbIlce.Items.Add("Emirdağ");
                cmbIlce.Items.Add("Evciler");
                cmbIlce.Items.Add("Hocalar");
                cmbIlce.Items.Add("İhsaniye");
                cmbIlce.Items.Add("İscehisar");
                cmbIlce.Items.Add("Kızılören");
                cmbIlce.Items.Add("Merkez");
                cmbIlce.Items.Add("Sandıklı");
                cmbIlce.Items.Add("Sinanpaşa");
                cmbIlce.Items.Add("Sultandağı");
                cmbIlce.Items.Add("Şuhut");
            }
            else if (cmbIl.SelectedItem.ToString() == "Ağrı")
            {
                cmbIlce.Items.Clear(); 
                cmbIlce.Items.Add("Ağrı Merkez");
                cmbIlce.Items.Add("Diyadin");
                cmbIlce.Items.Add("Doğubeyazıt");
                cmbIlce.Items.Add("Hamur");
                cmbIlce.Items.Add("Patnos");
                cmbIlce.Items.Add("Taşlıçay");
                cmbIlce.Items.Add("Tutak");
            }

            else if (cmbIl.SelectedItem.ToString() == "Aksaray")
            {
                cmbIlce.Items.Clear(); 
                cmbIlce.Items.Add("Ağaçören");
                cmbIlce.Items.Add("Eskil");
                cmbIlce.Items.Add("Güzelyurt");
                cmbIlce.Items.Add("Kızılkaya");
                cmbIlce.Items.Add("Merkez");
                cmbIlce.Items.Add("Sarayönü");
                cmbIlce.Items.Add("Selime");
                cmbIlce.Items.Add("Kızılkaya");
                cmbIlce.Items.Add("Ortaköy");
                cmbIlce.Items.Add("Şereflikoçhisar");
            }
            else if (cmbIl.SelectedItem.ToString() == "Amasya")
            {
                cmbIlce.Items.Clear(); 
                cmbIlce.Items.Add("Amasya Merkez");
                cmbIlce.Items.Add("Göynücek");
                cmbIlce.Items.Add("Gümüşhacıköy");
                cmbIlce.Items.Add("Hamamözü");
                cmbIlce.Items.Add("Merzifon");
                cmbIlce.Items.Add("Suluova");
                cmbIlce.Items.Add("Taşova");
            }
            else if (cmbIl.SelectedItem.ToString() == "Ankara")
            {
                cmbIlce.Items.Clear(); 
                cmbIlce.Items.Add("Akyurt");
                cmbIlce.Items.Add("Altındağ");
                cmbIlce.Items.Add("Ayaş");
                cmbIlce.Items.Add("Bala");
                cmbIlce.Items.Add("Beypazarı");
                cmbIlce.Items.Add("Çamlıdere");
                cmbIlce.Items.Add("Çankaya");
                cmbIlce.Items.Add("Çubuk");
                cmbIlce.Items.Add("Elmadağ");
                cmbIlce.Items.Add("Gölbaşı");
                cmbIlce.Items.Add("Güdül");
                cmbIlce.Items.Add("Haymana");
                cmbIlce.Items.Add("Keçiören");
                cmbIlce.Items.Add("Kızılcahamam");
                cmbIlce.Items.Add("Mamak");
                cmbIlce.Items.Add("Nallıhan");
                cmbIlce.Items.Add("Polatlı");
                cmbIlce.Items.Add("Sincan");
                cmbIlce.Items.Add("Şereflikoçhisar");
                cmbIlce.Items.Add("Yenimahalle");
            }
            else if (cmbIl.SelectedItem.ToString() == "Antalya")
            {
                cmbIlce.Items.Clear(); 
                cmbIlce.Items.Add("Akseki");
                cmbIlce.Items.Add("Aksu");
                cmbIlce.Items.Add("Alanya");
                cmbIlce.Items.Add("Demre");
                cmbIlce.Items.Add("Döşemealtı");
                cmbIlce.Items.Add("Finike");
                cmbIlce.Items.Add("Gazipaşa");
                cmbIlce.Items.Add("Gündoğmuş");
                cmbIlce.Items.Add("Kaş");
                cmbIlce.Items.Add("Kemer");
                cmbIlce.Items.Add("Korkuteli");
                cmbIlce.Items.Add("Kumluca");
                cmbIlce.Items.Add("Manavgat");
                cmbIlce.Items.Add("Serik");
            }
            else if (cmbIl.SelectedItem.ToString() == "Artvin")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Arhavi");
                cmbIlce.Items.Add("Artvin Merkez");
                cmbIlce.Items.Add("Hopa");
                cmbIlce.Items.Add("Kemalpaşa");
                cmbIlce.Items.Add("Murgul");
                cmbIlce.Items.Add("Şavşat");
                cmbIlce.Items.Add("Yusufeli");
            }
            else if (cmbIl.SelectedItem.ToString() == "Aydın")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Bozdoğan");
                cmbIlce.Items.Add("Çine");
                cmbIlce.Items.Add("Efeler");
                cmbIlce.Items.Add("Germencik");
                cmbIlce.Items.Add("Karacasu");
                cmbIlce.Items.Add("Karpuzlu");
                cmbIlce.Items.Add("Köşk");
                cmbIlce.Items.Add("Nazilli");
                cmbIlce.Items.Add("Söke");
                cmbIlce.Items.Add("Yenipazar");
            }
            else if (cmbIl.SelectedItem.ToString() == "Balıkesir")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Altıeylül");
                cmbIlce.Items.Add("Ayvalık");
                cmbIlce.Items.Add("Balya");
                cmbIlce.Items.Add("Bandırma");
                cmbIlce.Items.Add("Bigadiç");
                cmbIlce.Items.Add("Dursunbey");
                cmbIlce.Items.Add("Edremit");
                cmbIlce.Items.Add("Gömeç");
                cmbIlce.Items.Add("Gönen");
                cmbIlce.Items.Add("Havran");
                cmbIlce.Items.Add("İvrindi");
                cmbIlce.Items.Add("Karesi");
                cmbIlce.Items.Add("Kepsut");
                cmbIlce.Items.Add("Marmara");
                cmbIlce.Items.Add("Savaştepe");
                cmbIlce.Items.Add("Sındırgı");
                cmbIlce.Items.Add("Susurluk");
            }
            else if (cmbIl.SelectedItem.ToString() == "Bilecik")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Bilecik Merkez");
                cmbIlce.Items.Add("İnhisar");
                cmbIlce.Items.Add("Gölpazarı");
                cmbIlce.Items.Add("Mihalıççık");
                cmbIlce.Items.Add("Osmaneli");
                cmbIlce.Items.Add("Pazaryeri");
                cmbIlce.Items.Add("Söğüt");
                cmbIlce.Items.Add("Yenipazar");
            }
            else if (cmbIl.SelectedItem.ToString() == "Bingöl")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Bingöl Merkez");
                cmbIlce.Items.Add("Adaklı");
                cmbIlce.Items.Add("Genç");
                cmbIlce.Items.Add("Kığı");
                cmbIlce.Items.Add("Solhan");
                cmbIlce.Items.Add("Yedisu");
            }
            else if (cmbIl.SelectedItem.ToString() == "Bitlis")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Bitlis Merkez");
                cmbIlce.Items.Add("Ahlat");
                cmbIlce.Items.Add("Güroymak");
                cmbIlce.Items.Add("Hizan");
                cmbIlce.Items.Add("Mutki");
                cmbIlce.Items.Add("Tatsiz");
            }
            else if (cmbIl.SelectedItem.ToString() == "Bolu")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Bolu Merkez");
                cmbIlce.Items.Add("Gerede");
                cmbIlce.Items.Add("Gökçedere");
                cmbIlce.Items.Add("Kıbrıscık");
                cmbIlce.Items.Add("Mengen");
                cmbIlce.Items.Add("Mudurnu");
                cmbIlce.Items.Add("Seben");
                cmbIlce.Items.Add("Yeniçağa");
            }
            else if (cmbIl.SelectedItem.ToString() == "Burdur")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Burdur Merkez");
                cmbIlce.Items.Add("Ağlasun");
                cmbIlce.Items.Add("Bucak");
                cmbIlce.Items.Add("Çavdır");
                cmbIlce.Items.Add("Gölhisar");
                cmbIlce.Items.Add("Kemer");
                cmbIlce.Items.Add("Tefenni");
                cmbIlce.Items.Add("Yeşilova");
            }
            else if (cmbIl.SelectedItem.ToString() == "Bursa")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Bursa Merkez");
                cmbIlce.Items.Add("Gemlik");
                cmbIlce.Items.Add("Gürsu");
                cmbIlce.Items.Add("İnegöl");
                cmbIlce.Items.Add("Karacabey");
                cmbIlce.Items.Add("Keles");
                cmbIlce.Items.Add("Mudanya");
                cmbIlce.Items.Add("Mustafakemalpaşa");
                cmbIlce.Items.Add("Nilüfer");
                cmbIlce.Items.Add("Orhaneli");
                cmbIlce.Items.Add("Orhangazi");
                cmbIlce.Items.Add("Yenişehir");
            }
            else if (cmbIl.SelectedItem.ToString() == "Çanakkale")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Çanakkale Merkez");
                cmbIlce.Items.Add("Ayvacık");
                cmbIlce.Items.Add("Bayramiç");
                cmbIlce.Items.Add("Biga");
                cmbIlce.Items.Add("Çan");
                cmbIlce.Items.Add("Ezine");
                cmbIlce.Items.Add("Gelibolu");
                cmbIlce.Items.Add("Lapseki");
                cmbIlce.Items.Add("Yenice");
            }
            else if (cmbIl.SelectedItem.ToString() == "Çankırı")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Çankırı Merkez");
                cmbIlce.Items.Add("Atkaracalar");
                cmbIlce.Items.Add("Çerkeş");
                cmbIlce.Items.Add("Eldivan");
                cmbIlce.Items.Add("Ilgaz");
                cmbIlce.Items.Add("Kızılkaya");
                cmbIlce.Items.Add("Korgun");
                cmbIlce.Items.Add("Kurşunlu");
                cmbIlce.Items.Add("Orta");
                cmbIlce.Items.Add("Şabanözü");
                cmbIlce.Items.Add("Yapraklı");
            }
            else if (cmbIl.SelectedItem.ToString() == "Denizli")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Denizli Merkez");
                cmbIlce.Items.Add("Acıpayam");
                cmbIlce.Items.Add("Babadağ");
                cmbIlce.Items.Add("Baklan");
                cmbIlce.Items.Add("Bekilli");
                cmbIlce.Items.Add("Beyağaç");
                cmbIlce.Items.Add("Çal");
                cmbIlce.Items.Add("Çameli");
                cmbIlce.Items.Add("Güney");
                cmbIlce.Items.Add("Honaz");
                cmbIlce.Items.Add("Kale");
                cmbIlce.Items.Add("Merkezefendi");
                cmbIlce.Items.Add("Pamukkale");
                cmbIlce.Items.Add("Serinhisar");
            }
            else if (cmbIl.SelectedItem.ToString() == "Diyarbakır")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Diyarbakır Merkez");
                cmbIlce.Items.Add("Bağlar");
                cmbIlce.Items.Add("Bismil");
                cmbIlce.Items.Add("Çermik");
                cmbIlce.Items.Add("Çınar");
                cmbIlce.Items.Add("Dicle");
                cmbIlce.Items.Add("Eğil");
                cmbIlce.Items.Add("Hani");
                cmbIlce.Items.Add("Hazro");
                cmbIlce.Items.Add("Kulp");
                cmbIlce.Items.Add("Lice");
                cmbIlce.Items.Add("Silvan");
                cmbIlce.Items.Add("Sur");
                cmbIlce.Items.Add("Yenişehir");
            }
            else if (cmbIl.SelectedItem.ToString() == "Edirne")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Edirne Merkez");
                cmbIlce.Items.Add("Alanlı");
                cmbIlce.Items.Add("Enez");
                cmbIlce.Items.Add("Havsa");
                cmbIlce.Items.Add("İpsala");
                cmbIlce.Items.Add("Köyceğiz");
                cmbIlce.Items.Add("Lalapaşa");
                cmbIlce.Items.Add("Meriç");
                cmbIlce.Items.Add("Süleymanpaşa");
                cmbIlce.Items.Add("Uzunköprü");
            }
            else if (cmbIl.SelectedItem.ToString() == "Elazığ")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Elazığ Merkez");
                cmbIlce.Items.Add("Ağın");
                cmbIlce.Items.Add("Arıcak");
                cmbIlce.Items.Add("Baskil");
                cmbIlce.Items.Add("Karakoçan");
                cmbIlce.Items.Add("Keban");
                cmbIlce.Items.Add("Maden");
                cmbIlce.Items.Add("Palu");
                cmbIlce.Items.Add("Sivrice");
            }
            else if (cmbIl.SelectedItem.ToString() == "Eskişehir")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Eskişehir Merkez");
                cmbIlce.Items.Add("Alpu");
                cmbIlce.Items.Add("Beylikova");
                cmbIlce.Items.Add("Çifteler");
                cmbIlce.Items.Add("Günyüzü");
                cmbIlce.Items.Add("Han");
                cmbIlce.Items.Add("İnönü");
                cmbIlce.Items.Add("Mahmudiye");
                cmbIlce.Items.Add("Mihalgazi");
                cmbIlce.Items.Add("Mihalıççık");
                cmbIlce.Items.Add("Odunpazarı");
                cmbIlce.Items.Add("Sarıcakaya");
                cmbIlce.Items.Add("Seyitgazi");
                cmbIlce.Items.Add("Tepebaşı");
            }
            else if (cmbIl.SelectedItem.ToString() == "Gaziantep")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Gaziantep Merkez");
                cmbIlce.Items.Add("Araban");
                cmbIlce.Items.Add("İslahiye");
                cmbIlce.Items.Add("Karkamış");
                cmbIlce.Items.Add("Nizip");
                cmbIlce.Items.Add("Nurdağı");
                cmbIlce.Items.Add("Oğuzeli");
                cmbIlce.Items.Add("Şahinbey");
                cmbIlce.Items.Add("Şehitkamil");
                cmbIlce.Items.Add("Yavuzeli");
            }
            else if (cmbIl.SelectedItem.ToString() == "Giresun")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Giresun Merkez");
                cmbIlce.Items.Add("Alucra");
                cmbIlce.Items.Add("Bulancak");
                cmbIlce.Items.Add("Çamoluk");
                cmbIlce.Items.Add("Çanakçı");
                cmbIlce.Items.Add("Dereli");
                cmbIlce.Items.Add("Doğankent");
                cmbIlce.Items.Add("Espiye");
                cmbIlce.Items.Add("Eynesil");
                cmbIlce.Items.Add("Görele");
                cmbIlce.Items.Add("Güce");
                cmbIlce.Items.Add("Keşap");
                cmbIlce.Items.Add("Piraziz");
                cmbIlce.Items.Add("Şebinkarahisar");
                cmbIlce.Items.Add("Tirebolu");
                cmbIlce.Items.Add("Yağlıdere");
            }
            else if (cmbIl.SelectedItem.ToString() == "Gümüşhane")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Gümüşhane Merkez");
                cmbIlce.Items.Add("Kelkit");
                cmbIlce.Items.Add("Köse");
                cmbIlce.Items.Add("Kürtün");
                cmbIlce.Items.Add("Şiran");
                cmbIlce.Items.Add("Torul");
            }
            else if (cmbIl.SelectedItem.ToString() == "Hakkâri")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Hakkâri Merkez");
                cmbIlce.Items.Add("Çukurca");
                cmbIlce.Items.Add("Derecik");
                cmbIlce.Items.Add("Şemdinli");
                cmbIlce.Items.Add("Yüksekova");
            }
            else if (cmbIl.SelectedItem.ToString() == "Hatay")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Hatay Merkez");
                cmbIlce.Items.Add("Altınözü");
                cmbIlce.Items.Add("Antakya");
                cmbIlce.Items.Add("Arsuz");
                cmbIlce.Items.Add("Belen");
                cmbIlce.Items.Add("Defne");
                cmbIlce.Items.Add("Dörtyol");
                cmbIlce.Items.Add("Erzin");
                cmbIlce.Items.Add("Hassa");
                cmbIlce.Items.Add("İskenderun");
                cmbIlce.Items.Add("Kırıkhan");
                cmbIlce.Items.Add("Kumlu");
                cmbIlce.Items.Add("Payas");
                cmbIlce.Items.Add("Reyhanlı");
                cmbIlce.Items.Add("Samandağ");
                cmbIlce.Items.Add("Yayladağı");
            }
            else if (cmbIl.SelectedItem.ToString() == "Iğdır")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Iğdır Merkez");
                cmbIlce.Items.Add("Aralık");
                cmbIlce.Items.Add("Karakoyunlu");
                cmbIlce.Items.Add("Tuzluca");
            }
            else if (cmbIl.SelectedItem.ToString() == "Isparta")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Isparta Merkez");
                cmbIlce.Items.Add("Aksu");
                cmbIlce.Items.Add("Atabey");
                cmbIlce.Items.Add("Eğirdir");
                cmbIlce.Items.Add("Gelendost");
                cmbIlce.Items.Add("Gönen");
                cmbIlce.Items.Add("Keçiborlu");
                cmbIlce.Items.Add("Senirkent");
                cmbIlce.Items.Add("Sütçüler");
                cmbIlce.Items.Add("Şarkikaraağaç");
                cmbIlce.Items.Add("Uluborlu");
                cmbIlce.Items.Add("Yalvaç");
                cmbIlce.Items.Add("Yenişarbademli");
            }
            else if (cmbIl.SelectedItem.ToString() == "İstanbul")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Adalar");
                cmbIlce.Items.Add("Arnavutköy");
                cmbIlce.Items.Add("Ataşehir");
                cmbIlce.Items.Add("Avcılar");
                cmbIlce.Items.Add("Bağcılar");
                cmbIlce.Items.Add("Bahçelievler");
                cmbIlce.Items.Add("Bakırköy");
                cmbIlce.Items.Add("Başakşehir");
                cmbIlce.Items.Add("Bayrampaşa");
                cmbIlce.Items.Add("Beşiktaş");
                cmbIlce.Items.Add("Beykoz");
                cmbIlce.Items.Add("Beylikdüzü");
                cmbIlce.Items.Add("Beyoğlu");
                cmbIlce.Items.Add("Büyükçekmece");
                cmbIlce.Items.Add("Çatalca");
                cmbIlce.Items.Add("Çekmeköy");
                cmbIlce.Items.Add("Esenler");
                cmbIlce.Items.Add("Esenyurt");
                cmbIlce.Items.Add("Eyüpsultan");
                cmbIlce.Items.Add("Fatih");
                cmbIlce.Items.Add("Gaziosmanpaşa");
                cmbIlce.Items.Add("Güngören");
                cmbIlce.Items.Add("Kadıköy");
                cmbIlce.Items.Add("Kağıthane");
                cmbIlce.Items.Add("Kartal");
                cmbIlce.Items.Add("Küçükçekmece");
                cmbIlce.Items.Add("Maltepe");
                cmbIlce.Items.Add("Pendik");
                cmbIlce.Items.Add("Sancaktepe");
                cmbIlce.Items.Add("Sarıyer");
                cmbIlce.Items.Add("Şile");
                cmbIlce.Items.Add("Şişli");
                cmbIlce.Items.Add("Sultanbeyli");
                cmbIlce.Items.Add("Sultangazi");
                cmbIlce.Items.Add("Tuzla");
                cmbIlce.Items.Add("Ümraniye");
                cmbIlce.Items.Add("Üsküdar");
                cmbIlce.Items.Add("Zeytinburnu");
            }
            else if (cmbIl.SelectedItem.ToString() == "Kahramanmaraş")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Dulkadiroğlu");
                cmbIlce.Items.Add("Kahramanmaraş Merkez");
                cmbIlce.Items.Add("Andırın");
                cmbIlce.Items.Add("Çağlayancerit");
                cmbIlce.Items.Add("Ekinözü");
                cmbIlce.Items.Add("Elbistan");
                cmbIlce.Items.Add("Göksun");
                cmbIlce.Items.Add("Nurhak");
                cmbIlce.Items.Add("Pazarcık");
                cmbIlce.Items.Add("Türkoğlu");
            }
            else if (cmbIl.SelectedItem.ToString() == "Karabük")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Eskipazar");
                cmbIlce.Items.Add("Karabük Merkez");
                cmbIlce.Items.Add("Ovacık");
                cmbIlce.Items.Add("Safranbolu");
                cmbIlce.Items.Add("Yenice");
            }
            else if (cmbIl.SelectedItem.ToString() == "Karaman")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Karaman Merkez");
                cmbIlce.Items.Add("Ayrancı");
                cmbIlce.Items.Add("Başyayla");
                cmbIlce.Items.Add("Ermenek");
                cmbIlce.Items.Add("Kazımkarabekir");
                cmbIlce.Items.Add("Sarıveliler");
            }
            else if (cmbIl.SelectedItem.ToString() == "Kars")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Ardahan");
                cmbIlce.Items.Add("Kars Merkez");
                cmbIlce.Items.Add("Akyaka");
                cmbIlce.Items.Add("Kağızman");
                cmbIlce.Items.Add("Sarıkamış");
                cmbIlce.Items.Add("Selim");
                cmbIlce.Items.Add("Susuz");
            }
            else if (cmbIl.SelectedItem.ToString() == "Kastamonu")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Abana");
                cmbIlce.Items.Add("Ağlı");
                cmbIlce.Items.Add("Araç");
                cmbIlce.Items.Add("Cide");
                cmbIlce.Items.Add("Çatalzeytin");
                cmbIlce.Items.Add("Devrekani");
                cmbIlce.Items.Add("Doğanyurt");
                cmbIlce.Items.Add("Daday");
                cmbIlce.Items.Add("Hanönü");
                cmbIlce.Items.Add("İhsangazi");
                cmbIlce.Items.Add("Kastamonu Merkez");
                cmbIlce.Items.Add("Küre");
                cmbIlce.Items.Add("Pınarbaşı");
                cmbIlce.Items.Add("Şenpazar");
                cmbIlce.Items.Add("Taşköprü");
                cmbIlce.Items.Add("Tosya");
            }
            else if (cmbIl.SelectedItem.ToString() == "Kayseri")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Akkışla");
                cmbIlce.Items.Add("Bünyan");
                cmbIlce.Items.Add("Develi");
                cmbIlce.Items.Add("Felahiye");
                cmbIlce.Items.Add("Hacılar");
                cmbIlce.Items.Add("İncesu");
                cmbIlce.Items.Add("Kocasinan");
                cmbIlce.Items.Add("Melikgazi");
                cmbIlce.Items.Add("Özvatan");
                cmbIlce.Items.Add("Pınarbaşı");
                cmbIlce.Items.Add("Sarıoğlan");
                cmbIlce.Items.Add("Sarıbeyler");
                cmbIlce.Items.Add("Talas");
                cmbIlce.Items.Add("Kayserspor");
            }
            else if (cmbIl.SelectedItem.ToString() == "Kırıkkale")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Balışeyh");
                cmbIlce.Items.Add("Bahşılı");
                cmbIlce.Items.Add("Çelebi");
                cmbIlce.Items.Add("Delice");
                cmbIlce.Items.Add("Karakeçili");
                cmbIlce.Items.Add("Keskin");
                cmbIlce.Items.Add("Kırıkkale Merkez");
                cmbIlce.Items.Add("Sulakyurt");
                cmbIlce.Items.Add("Yahşihan");
            }
            else if (cmbIl.SelectedItem.ToString() == "Kırklareli")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Babaeski");
                cmbIlce.Items.Add("Demirköy");
                cmbIlce.Items.Add("Kofçaz");
                cmbIlce.Items.Add("Lüleburgaz");
                cmbIlce.Items.Add("Pehlivanköy");
                cmbIlce.Items.Add("Pınarhisar");
                cmbIlce.Items.Add("Vize");
                cmbIlce.Items.Add("Kırklareli Merkez");
            }
            else if (cmbIl.SelectedItem.ToString() == "Kırşehir")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Akpınar");
                cmbIlce.Items.Add("Akçakent");
                cmbIlce.Items.Add("Boztepe");
                cmbIlce.Items.Add("Çiçekdağı");
                cmbIlce.Items.Add("Kaman");
                cmbIlce.Items.Add("Mucur");
                cmbIlce.Items.Add("Kırşehir Merkez");
            }
            else if (cmbIl.SelectedItem.ToString() == "Konya")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Ahırlı");
                cmbIlce.Items.Add("Akşehir");
                cmbIlce.Items.Add("Beyşehir");
                cmbIlce.Items.Add("Bozkır");
                cmbIlce.Items.Add("Çumra");
                cmbIlce.Items.Add("Derbent");
                cmbIlce.Items.Add("Doğanhisar");
                cmbIlce.Items.Add("Emirgazi");
                cmbIlce.Items.Add("Ereğli");
                cmbIlce.Items.Add("Güneyyurt");
                cmbIlce.Items.Add("Hüyük");
                cmbIlce.Items.Add("Kadınhanı");
                cmbIlce.Items.Add("Karapınar");
                cmbIlce.Items.Add("Kulu");
                cmbIlce.Items.Add("Meram");
                cmbIlce.Items.Add("Sarayönü");
                cmbIlce.Items.Add("Selçuklu");
                cmbIlce.Items.Add("Seydişehir");
                cmbIlce.Items.Add("Yunak");
                cmbIlce.Items.Add("Konya Merkez");
            }
            else if (cmbIl.SelectedItem.ToString() == "Kütahya")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Altıntaş");
                cmbIlce.Items.Add("Aslanapa");
                cmbIlce.Items.Add("Çavdarhisar");
                cmbIlce.Items.Add("Domaniç");
                cmbIlce.Items.Add("Dumlupınar");
                cmbIlce.Items.Add("Hisarcık");
                cmbIlce.Items.Add("İhsaniye");
                cmbIlce.Items.Add("Kütahya Merkez");
                cmbIlce.Items.Add("Pazarlar");
                cmbIlce.Items.Add("Simav");
                cmbIlce.Items.Add("Şaphane");
                cmbIlce.Items.Add("Tavşanlı");
            }
            else if (cmbIl.SelectedItem.ToString() == "Malatya")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Akçadağ");
                cmbIlce.Items.Add("Battalgazi");
                cmbIlce.Items.Add("Darende");
                cmbIlce.Items.Add("Doğanşehir");
                cmbIlce.Items.Add("Hekimhan");
                cmbIlce.Items.Add("Kale");
                cmbIlce.Items.Add("Kuluncak");
                cmbIlce.Items.Add("Pütürge");
                cmbIlce.Items.Add("Yazıhan");
                cmbIlce.Items.Add("Yeşilyurt");
                cmbIlce.Items.Add("Malatya Merkez");
            }
            else if (cmbIl.SelectedItem.ToString() == "Manisa")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Akhisar");
                cmbIlce.Items.Add("Alaşehir");
                cmbIlce.Items.Add("Demirci");
                cmbIlce.Items.Add("Gördes");
                cmbIlce.Items.Add("Kula");
                cmbIlce.Items.Add("Salihli");
                cmbIlce.Items.Add("Sarıgöl");
                cmbIlce.Items.Add("Saruhanlı");
                cmbIlce.Items.Add("Turgutlu");
                cmbIlce.Items.Add("Şehzadeler");
                cmbIlce.Items.Add("Yunusemre");
                cmbIlce.Items.Add("Manisa Merkez");
            }
            else if (cmbIl.SelectedItem.ToString() == "Mardin")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Artuklu");
                cmbIlce.Items.Add("Dargeçit");
                cmbIlce.Items.Add("Derik");
                cmbIlce.Items.Add("Kızıltepe");
                cmbIlce.Items.Add("Mazıdağı");
                cmbIlce.Items.Add("Midyat");
                cmbIlce.Items.Add("Nusaybin");
                cmbIlce.Items.Add("Ömerli");
                cmbIlce.Items.Add("Savur");
                cmbIlce.Items.Add("Mardin Merkez");
            }
            else if (cmbIl.SelectedItem.ToString() == "Muğla")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Bodrum");
                cmbIlce.Items.Add("Dalaman");
                cmbIlce.Items.Add("Datça");
                cmbIlce.Items.Add("Kavaklıdere");
                cmbIlce.Items.Add("Köyceğiz");
                cmbIlce.Items.Add("Marmaris");
                cmbIlce.Items.Add("Menteşe");
                cmbIlce.Items.Add("Ortaca");
                cmbIlce.Items.Add("Seydikemer");
                cmbIlce.Items.Add("Ula");
                cmbIlce.Items.Add("Fethiye");
                cmbIlce.Items.Add("Muğla Merkez");
            }
            else if (cmbIl.SelectedItem.ToString() == "Muş")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Bulanık");
                cmbIlce.Items.Add("Hasköy");
                cmbIlce.Items.Add("Korkut");
                cmbIlce.Items.Add("Malazgirt");
                cmbIlce.Items.Add("Merkez");
                cmbIlce.Items.Add("Varto");
            }
            else if (cmbIl.SelectedItem.ToString() == "Nevşehir")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Avanos");
                cmbIlce.Items.Add("Derinkuyu");
                cmbIlce.Items.Add("Gülşehir");
                cmbIlce.Items.Add("Hacıbektaş");
                cmbIlce.Items.Add("Kozaklı");
                cmbIlce.Items.Add("Nevşehir Merkez");
                cmbIlce.Items.Add("Acıgöl");
                cmbIlce.Items.Add("Avanos");
                cmbIlce.Items.Add("Nevşehir");
            }
            else if (cmbIl.SelectedItem.ToString() == "Niğde")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Altunhisar");
                cmbIlce.Items.Add("Bor");
                cmbIlce.Items.Add("Çamardı");
                cmbIlce.Items.Add("Niğde Merkez");
                cmbIlce.Items.Add("Ulukışla");
            }
            else if (cmbIl.SelectedItem.ToString() == "Ordu")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Altınordu");
                cmbIlce.Items.Add("Aybastı");
                cmbIlce.Items.Add("Çamaş");
                cmbIlce.Items.Add("Çatalpınar");
                cmbIlce.Items.Add("Fatsa");
                cmbIlce.Items.Add("Gölköy");
                cmbIlce.Items.Add("Gülyalı");
                cmbIlce.Items.Add("Kabadüz");
                cmbIlce.Items.Add("Korgan");
                cmbIlce.Items.Add("Kumru");
                cmbIlce.Items.Add("Mesudiye");
                cmbIlce.Items.Add("Perşembe");
                cmbIlce.Items.Add("Ulubey");
                cmbIlce.Items.Add("Ünye");
            }
            else if (cmbIl.SelectedItem.ToString() == "Osmaniye")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Bahçe");
                cmbIlce.Items.Add("Düziçi");
                cmbIlce.Items.Add("Hasanbeyli");
                cmbIlce.Items.Add("Kadirli");
                cmbIlce.Items.Add("Merkez");
                cmbIlce.Items.Add("Sumbas");
                cmbIlce.Items.Add("Toprakkale");
            }
            else if (cmbIl.SelectedItem.ToString() == "Rize")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Ardeşen");
                cmbIlce.Items.Add("Çamlıhemşin");
                cmbIlce.Items.Add("Fındıklı");
                cmbIlce.Items.Add("Güneysu");
                cmbIlce.Items.Add("İkizdere");
                cmbIlce.Items.Add("Kalkandere");
                cmbIlce.Items.Add("Pazar");
                cmbIlce.Items.Add("Rize Merkez");
                cmbIlce.Items.Add("İyidere");
                cmbIlce.Items.Add("Çayeli");
            }
            else if (cmbIl.SelectedItem.ToString() == "Sakarya")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Adapazarı");
                cmbIlce.Items.Add("Akyazı");
                cmbIlce.Items.Add("Arifiye");
                cmbIlce.Items.Add("Erenler");
                cmbIlce.Items.Add("Ferizli");
                cmbIlce.Items.Add("Geyve");
                cmbIlce.Items.Add("Hendek");
                cmbIlce.Items.Add("Karapürçek");
                cmbIlce.Items.Add("Karasu");
                cmbIlce.Items.Add("Kaynarca");
                cmbIlce.Items.Add("Kocaali");
                cmbIlce.Items.Add("Söğütlü");
                cmbIlce.Items.Add("Serdivan");
                cmbIlce.Items.Add("Pamukova");
                cmbIlce.Items.Add("Sapanca");
            }
            else if (cmbIl.SelectedItem.ToString() == "Samsun")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Ayvacık");
                cmbIlce.Items.Add("Bafra");
                cmbIlce.Items.Add("Canik");
                cmbIlce.Items.Add("Çarşamba");
                cmbIlce.Items.Add("Havza");
                cmbIlce.Items.Add("Kavak");
                cmbIlce.Items.Add("Ladik");
                cmbIlce.Items.Add("Salıpazarı");
                cmbIlce.Items.Add("Tekkeköy");
                cmbIlce.Items.Add("Vezirköprü");
                cmbIlce.Items.Add("Yakakent");
                cmbIlce.Items.Add("Samsun Merkez");
            }
            else if (cmbIl.SelectedItem.ToString() == "Siirt")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Aydınlar");
                cmbIlce.Items.Add("Baykan");
                cmbIlce.Items.Add("Batman");
                cmbIlce.Items.Add("Eruh");
                cmbIlce.Items.Add("Kurtalan");
                cmbIlce.Items.Add("Pervari");
                cmbIlce.Items.Add("Siirt Merkez");
                cmbIlce.Items.Add("Şirvan");
            }
            else if (cmbIl.SelectedItem.ToString() == "Sinop")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Ayancık");
                cmbIlce.Items.Add("Boyabat");
                cmbIlce.Items.Add("Dikmen");
                cmbIlce.Items.Add("Erfelek");
                cmbIlce.Items.Add("Gerze");
                cmbIlce.Items.Add("Saraydüzü");
                cmbIlce.Items.Add("Sinop Merkez");
                cmbIlce.Items.Add("Türkeli");
            }
            else if (cmbIl.SelectedItem.ToString() == "Sivas")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Akıncılar");
                cmbIlce.Items.Add("Altınyayla");
                cmbIlce.Items.Add("Divriği");
                cmbIlce.Items.Add("Doğanşar");
                cmbIlce.Items.Add("Gemerek");
                cmbIlce.Items.Add("Gölova");
                cmbIlce.Items.Add("Hafik");
                cmbIlce.Items.Add("İmranlı");
                cmbIlce.Items.Add("Kangal");
                cmbIlce.Items.Add("Koyulhisar");
                cmbIlce.Items.Add("Mazıdağı");
                cmbIlce.Items.Add("Sivas Merkez");
                cmbIlce.Items.Add("Şarkışla");
                cmbIlce.Items.Add("Suşehri");
                cmbIlce.Items.Add("Zara");
            }
            else if (cmbIl.SelectedItem.ToString() == "Tekirdağ")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Çerkezköy");
                cmbIlce.Items.Add("Çorlu");
                cmbIlce.Items.Add("Ergene");
                cmbIlce.Items.Add("Hayrabolu");
                cmbIlce.Items.Add("Malkara");
                cmbIlce.Items.Add("Muratlı");
                cmbIlce.Items.Add("Saray");
                cmbIlce.Items.Add("Şarköy");
                cmbIlce.Items.Add("Tekirdağ Merkez");
            }
            else if (cmbIl.SelectedItem.ToString() == "Tokat")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Artova");
                cmbIlce.Items.Add("Başçiftlik");
                cmbIlce.Items.Add("Erbaa");
                cmbIlce.Items.Add("Niksar");
                cmbIlce.Items.Add("Pazar");
                cmbIlce.Items.Add("Reşadiye");
                cmbIlce.Items.Add("Sulusaray");
                cmbIlce.Items.Add("Tokat Merkez");
                cmbIlce.Items.Add("Turhal");
                cmbIlce.Items.Add("Zile");
            }
            else if (cmbIl.SelectedItem.ToString() == "Trabzon")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Akçaabat");
                cmbIlce.Items.Add("Araklı");
                cmbIlce.Items.Add("Arsin");
                cmbIlce.Items.Add("Beşikdüzü");
                cmbIlce.Items.Add("Çarşıbaşı");
                cmbIlce.Items.Add("Dernekpazarı");
                cmbIlce.Items.Add("Düzköy");
                cmbIlce.Items.Add("Hayrat");
                cmbIlce.Items.Add("Köprübaşı");
                cmbIlce.Items.Add("Maçka");
                cmbIlce.Items.Add("Of");
                cmbIlce.Items.Add("Sürmene");
                cmbIlce.Items.Add("Şalpazarı");
                cmbIlce.Items.Add("Tonya");
                cmbIlce.Items.Add("Vakfıkebir");
                cmbIlce.Items.Add("Yomra");
                cmbIlce.Items.Add("Trabzon Merkez");
            }
            else if (cmbIl.SelectedItem.ToString() == "Tunceli")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Çemişgezek");
                cmbIlce.Items.Add("Hozat");
                cmbIlce.Items.Add("Mazgirt");
                cmbIlce.Items.Add("Nazımiye");
                cmbIlce.Items.Add("Ovacık");
                cmbIlce.Items.Add("Pertek");
                cmbIlce.Items.Add("Tunceli Merkez");
            }
            else if (cmbIl.SelectedItem.ToString() == "Şanlıurfa")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Akçakale");
                cmbIlce.Items.Add("Birecik");
                cmbIlce.Items.Add("Bozova");
                cmbIlce.Items.Add("Ceylanpınar");
                cmbIlce.Items.Add("Eyyübiye");
                cmbIlce.Items.Add("Haliliye");
                cmbIlce.Items.Add("Hilvan");
                cmbIlce.Items.Add("Karaköprü");
                cmbIlce.Items.Add("Siverek");
                cmbIlce.Items.Add("Viranşehir");
                cmbIlce.Items.Add("Şanlıurfa Merkez");
            }
            else if (cmbIl.SelectedItem.ToString() == "Şırnak")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Beytüşşebap");
                cmbIlce.Items.Add("Cizre");
                cmbIlce.Items.Add("İdil");
                cmbIlce.Items.Add("Mardin");
                cmbIlce.Items.Add("Silopi");
                cmbIlce.Items.Add("Şırnak Merkez");
            }
            else if (cmbIl.SelectedItem.ToString() == "Uşak")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Banaz");
                cmbIlce.Items.Add("Eşme");
                cmbIlce.Items.Add("Karahallı");
                cmbIlce.Items.Add("Merkez");
                cmbIlce.Items.Add("Sivaslı");
                cmbIlce.Items.Add("Ulubey");
            }
            else if (cmbIl.SelectedItem.ToString() == "Van")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Bahçesaray");
                cmbIlce.Items.Add("Edremit");
                cmbIlce.Items.Add("Gevaş");
                cmbIlce.Items.Add("Gürpınar");
                cmbIlce.Items.Add("İpekyolu");
                cmbIlce.Items.Add("Muradiye");
                cmbIlce.Items.Add("Özalp");
                cmbIlce.Items.Add("Saray");
                cmbIlce.Items.Add("Tuşba");
                cmbIlce.Items.Add("Çaldıran");
                cmbIlce.Items.Add("Çatak");
            }
            else if (cmbIl.SelectedItem.ToString() == "Yalova")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Altınova");
                cmbIlce.Items.Add("Armutlu");
                cmbIlce.Items.Add("Çınarcık");
                cmbIlce.Items.Add("Çiftlikköy");
                cmbIlce.Items.Add("Merkez");
                cmbIlce.Items.Add("Termal");
            }
            else if (cmbIl.SelectedItem.ToString() == "Yozgat")
            {
                cmbIlce.Items.Clear(); // Önceki ilçeleri temizle
                cmbIlce.Items.Add("Akdağmadeni");
                cmbIlce.Items.Add("Aydıncık");
                cmbIlce.Items.Add("Çayıralan");
                cmbIlce.Items.Add("Kadışehri");
                cmbIlce.Items.Add("Merkez");
                cmbIlce.Items.Add("Saraykent");
                cmbIlce.Items.Add("Şefaatli");
                cmbIlce.Items.Add("Yenifakılı");
                cmbIlce.Items.Add("Yerköy");
            }
            else if (cmbIl.SelectedItem.ToString() == "Zonguldak")
            {
                cmbIlce.Items.Clear(); 
                cmbIlce.Items.Add("Alaplı");
                cmbIlce.Items.Add("Çaycuma");
                cmbIlce.Items.Add("Devrek");
                cmbIlce.Items.Add("Ereğli");
                cmbIlce.Items.Add("Gökçebey");
                cmbIlce.Items.Add("Kilimli");
                cmbIlce.Items.Add("Merkez");
                cmbIlce.Items.Add("Zonguldak");
            }



        }

        private void kayitOl_Load(object sender, EventArgs e)
        {
           

        }

        private void cmbIlce_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtAd_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtSoyad_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtAdres_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtAdresDevami_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtPostaKodu_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtAd_MouseClick(object sender, MouseEventArgs e)
        {
            txtAd.Clear();
        }

        private void txtSoyad_MouseClick(object sender, MouseEventArgs e)
        {
            txtSoyad.Clear(); 
        }

        private void txtAdres_MouseClick(object sender, MouseEventArgs e)
        {
            txtAdres.Clear();
        }

        private void txtAdresDevami_MouseClick(object sender, MouseEventArgs e)
        {
            txtAdresDevami.Clear();
        }

        private void txtPostaKodu_MouseClick(object sender, MouseEventArgs e)
        {
            txtPostaKodu.Clear(); 
        }

        private void txtEmail_MouseClick(object sender, MouseEventArgs e)
        {
            txtEmail.Clear();
        }
    }
}
