using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Görsel_Prog_Projesi
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 kategoriformu= new Form2();
            kategoriformu.Show();
            this.Hide();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            if (Convert.ToInt32(label3.Text) > Convert.ToInt32(label4.Text))
            {
                label5.Text = "Tebrikler";
            }
            else if (Convert.ToInt32(label3.Text) == Convert.ToInt32(label4.Text))
            {
                label5.Text = "Çok yakındı";
            }
            if (Convert.ToInt32(label4.Text) > Convert.ToInt32(label3.Text))
            {
                label5.Text = "Sağlık olsun bir daha dene";
            }
            
                
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 kayitEkrani= new Form1();
            kayitEkrani.Show();
            this.Hide();
        }
    }
}
