using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace otobüs_bilet_otomasyonu_Simay_Gür_20232452014
{
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1(); // Açılacak yeni form
            form.Show();                  // Yeni formu göster
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 form = new Form4(); // Açılacak yeni form
            form.Show();                  // Yeni formu göster
            this.Hide();
        }
    }
}
