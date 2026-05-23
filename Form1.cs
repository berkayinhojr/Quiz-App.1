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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
            pictureBox3.Visible = false;

            textBox1.Visible = false;
            textBox2.Visible = false;

            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;

            button1.Visible = false;

         
            // üye ekranı açılınca ekrana gelecek şeyler
          
            label7.Visible = true;
            label8.Visible = true;

            textBox3.Visible = true;
            textBox4.Visible = true;  
            
            button3.Visible = true;
            






        }

        private void button3_Click(object sender, EventArgs e)
        {
            //üye olma erkanının kodları
            
            label5.Text = textBox4.Text;
            label6.Text = textBox3.Text;

            // giriş ekranı açılışı sonrası kodları

            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;

            textBox1.Visible = true;
            textBox2.Visible = true;

            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;

            button1.Visible = true;

            label7.Visible = false;
            label8.Visible = false;

            textBox3.Visible = false;
            textBox4.Visible = false;

            button3.Visible = false;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text == label5.Text && textBox2.Text == label6.Text)
            {
                Form2 kategoriformu = new Form2();
                kategoriformu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı giriş yaptınız");
                textBox1.Clear();
                textBox2.Clear();
            }
        }
    }
}
