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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        //butonlara basıldığında kategorileri belirliyor
        private void button1_Click(object sender, EventArgs e)
        {
            Form3 quiz = new Form3("spor");
            quiz.Show();
            this.Hide();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 quiz = new Form3("tarih");
            quiz.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 quiz = new Form3("bilim");
            quiz.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form3 quiz = new Form3("genel kultur");
            quiz.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form3 quiz = new Form3("cografya");
            quiz.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 quiz = new Form3("karisik");
            quiz.Show();
            this.Hide();
        }
    }
}
