using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Görsel_Prog_Projesi
{
    public partial class Form3 : Form
    {
        string kategori;
        string[] sorular;
        string[,] siklar;
        string[] dogrular;
        int soruNo = 0;
        int dogru = 0;
        int yanlis = 0;
        int sure;
        string secilen = "";
        Random rnd= new Random();
        List<int> sorulanSorular = new List<int>();
        int aktifSoru;
        int a;


        public Form3(string gelenKategori)
        {
            InitializeComponent();
            kategori= gelenKategori;
            SorulariYukle();
            SoruGoster();
        }

        //kategorilere göre soruları stringlere ekliyor
        void SorulariYukle()
        {
            if(kategori == "spor")
            {
                sorular = new string[]
                {
                   "Futbolda bir takım sahaya kaç oyuncuyla çıkar?",
                   "Basketbolda üç sayı çizgisinin dışından atılan başarılı şut kaç sayı kazandırır?",
                   "Olimpiyat halkaları kaç tanedir?",
                   "Voleybolda bir takım sahada kaç oyuncuyla oynar?",
                   "FIFA Dünya Kupası hangi spor dalına aittir?",
                   "Hangi spor dalında 'ace' terimi kullanılır?",
                   "NBA hangi spor ligiyle ilgilidir?",
                   "Sarı kart hangi spor dalında kullanılır?",
                   "Futbolda bir maçta hat-trick yapmak ne anlama gelir?",
                   "Teniste maçın başlangıç vuruşuna ne denir?"
                };
                siklar = new string[,]
                {
                    {"9","10","11","12"},
                    {"2","3","4","5" },
                    {"4","5","6","7" },
                    {"5","6","7","8"},
                    {"Basketbol","Tenis","Futbol","Voleybol"},
                    {"Güreş","Futbol","Boks","Tenis"},
                    {"Basketbol","Futbol","Beyzbol","Yüzme"},
                    {"Futbol","Tenis","Basketbol","Atletizm"},
                    {"3 asist yapmak","3 gol atmak","3 penaltı kaçırmak","3 sarı kart görmek"},
                    {"Servis","Şut","Pas","Blok"}
                };
                dogrular = new string[]
                {
                    "11",
                    "3",
                    "5",
                    "6",
                    "Futbol",
                    "Tenis",
                    "Basketbol",
                    "Futbol",
                    "3 gol atmak",
                    "Servis"
                };
             
            }
            else if (kategori == "tarih")
            {
                sorular = new string[]
                {
                    "İstanbul'un Fethi hangi yılda gercekleşmiştir?",
                    "Türkiye Cumhuriyeti'nin ilanı hangi tarihte gerçekleşmiştir?",
                    "Malazgirt Meydan Muharebesi hangi devletler arasında yapılmıştır?",
                    "Birinci Dünya Savaşı hangi yılda başlamıştır?",
                    "Kurtuluş Savaşı hangi tarihte başlamıştır?",
                    "Fransız Devrimi hangi yılda gerçekleşmiştir?",
                    "Hangi uygarlık piramitleriyle bilinir?",
                    "Amerika kıtasına ulaşan kaşif kimdir?",
                    "Çanakkale Savaşı hangi savaş sırasında gerçekleşmiştir?",
                    "Osmanlı Devleti'nin ilk padişahı kimdir?"

                };
                siklar = new string[,]
                {
                    {"1451","1452","1453","1454"},
                    {"23 Nisan 1920","19 Mayıs 1919","29 Ekim 1923","30 Ağustos 1922"},
                    {"Osmanlı-Bizans","Selçuklu-Bizans","Osmanlı-Selçuklu","Roma-Pers"},
                    {"1912","1913","1914","1915"},
                    {"19 Mayıs 1919","29 Ekim 1923","23 Nisan 1920","30 Ağustos 1922"},
                    {"1776","1789","1804","1812"},
                    {"Roma","Yunan","Çin","Mısır"},
                    {"Marco Polo","Vasco da Gama","Kristof Kolomb","Ferdinand Magellan"},
                    {"Balkan Savaşları","1.Dünya Savaşı","2.Dünya Savaşı","Kurtuluş Savaşı"},
                    {"Orhan Gazi","Yıldırım Beyazıd","Osman Gazi","Fatih Sultan Mehmet"}

                };
                dogrular = new string[]
                {
                    "1453",
                    "29 Ekim 1923",
                    "Selçuklu-Bizans",
                    "1914",
                    "19 Mayıs 1919",
                    "1789",
                    "Mısır",
                    "Kristof Kolomb",
                    "1.Dünya Savaşı",
                    "Osman Gazi"
                };
            }
            else if(kategori == "bilim")
            {
                sorular = new string[]
                {
                    "Dünyanın etrafında dönen doğal uydu hangisidir?",
                    "İnsan vücudundaki en büyük organ hangisidir?",
                    "Bitkiler kendi besinlerini üretirken hangi işlemi yapar",
                    "Güneş Sistemi'ndeki en büyük gezegen hangisidir?",
                    "Elektriği iyi ileten maddelere ne ad verilir?",
                    "İnsanlar hangi gazı soluyarak hayatta kalır?",
                    "Atomun merkezine ne ad verilir?",
                    "Ses boşlukta nasıl yayılır?",
                    "İnsan vücudunda oksijen taşıyan hücreler hangileridir?",
                    "Metal ve ametal madde arasında hangi tür bağ oluşur?"
                };
                siklar = new string[,]
                {
                    {"Güneş","Mars","Ay","Venüs"},
                    {"Kalp","Deri","Akciğer","Karaciğer"},
                    {"Fotosentez","Solunum","Sindirim","Fermantasyon"},
                    {"Venüs","Mars","Jüpiter","Satürn"},
                    {"Yalıtkan","Gaz","İletken","Yarı iletken"},
                    {"Karbondioksit","Oksijen","Hidrojen","Azot"},
                    {"Çekirdek","Elektron","Proton","Yörünge"},
                    {"Hızlı yayılır","Yavaş yayılır","Yayılmaz","Işık hızında yayılır"},
                    {"Beyaz kan hücreleri","Sinir hücreleri","Alyuvarlar","Kas hücreleri"},
                    {"İyonik bağ","Metalik bağ","Oluşmaz","Hidrojen bağı"}
                };
                dogrular = new string[]
                {
                    "Ay",
                    "Deri",
                    "Fotosentez",
                    "Jüpiter",
                    "İletken",
                    "Oksijen",
                    "Çekirdek",
                    "Yayılmaz",
                    "Alyuvarlar",
                    "İyonik bağ"
                };
            }
            else if (kategori =="genel kultur")
            {
                sorular = new string[]
                {
                    "Türkiye'nin başkenti neresidir?",
                    "Dünyanın en büyük okyanusu hangisidir?",
                    "Bir yılda kaç ay 28 gün içerir?",
                    "Ay'a ilk ayak basan kişi kimdir?",
                    "Hangi gezegen 'Kızıl Gezegen' olarak bilinir?",
                    "Dünya üzerinde en çok konuşulan ana dil hangisidir?",
                    "Hangi hayvan memeli sınıfında değildir?",
                    "Türkiye'nin en uzun nehri hangisidir?",
                    "Google hangi alanda faaliyet göstermektedir?",
                    "The Matrix filmi hangi türdedir?"
                };
                siklar = new string[,]
                {
                    {"İstanbul","Ankara","Mersin","Bursa"},
                    {"Atlas","Hint","Pasifik","Arktik"},
                    {"1","2","6","12"},
                    {"Yuri Gagarin","Neil Armstrong","Buzz Aldrin","Alper Gezeravcı"},
                    {"Venüs","Mars","Satürn","Jüpiter"},
                    {"İngilizce","İspanyolca","Mandarin Çincesi","Türkçe"},
                    {"Yunus","Yarasa","Penguen","Balina"},
                    {"Fırat","Dicle","Kızılırmak","Sakarya"},
                    {"Otomotiv","Teknoloji","Tekstil","Gıda"},
                    {"Komedi","Romantik","Bilim kurgu","Belgesel"}

                };
                dogrular = new string[]
                {
                    "Ankara",
                    "Pasifik",
                    "12",
                    "Neil Armstrong",
                    "Mars",
                    "Mandarin Çincesi",
                    "Penguen",
                    "Kızılırmak",
                    "Teknoloji",
                    "Bilim kurgu"
                };
            }
            else if(kategori == "cografya")
            {
                sorular = new string[]
                {
                    "Dünya’nın ekseninin eğikliği kaç derecedir?",
                    "Dünyanın en uzun nehri hangisidir?",
                    "Hangi kıta en büyük yüzölçümüne sahiptir?",
                    "Dünyanın en yüksek dağı hangisidir?",
                    "Hangi ülke iki kıta arasında yer alır?",
                    "Türkiye'nin batısında hangi deniz bulunur?",
                    "Dünya'da kaç tane kıta vardır?",
                    "Türkiye'nin en büyük gölü hangisidir?",
                    "Ekvator çizgisi hangi kıtadan geçmez?",
                    "Türkiye'de nüfusu en fazla olan 3. şehir hangisidir?"
                };
                siklar = new string[,]
                {
                    {"10","15","23.5","27"},
                    {"Amazon","Nil","Mississippi","Fırat"},
                    {"Avrupa","Asya","Afrika","Kuzey Amerika" },
                    {"Ağrı","Everest","Elbruz","Palandöken" },
                    {"Almanya","Hindistan","Japonya","Türkiye" },
                    {"Karadeniz","Akdeniz","Ege","Marmara" },
                    {"3","5","7","9" },
                    {"Tuz","Beyşehir","Eğirdir","Van" },
                    {"Afrika","Asya","Güney Amerika","Antarktika"},
                    {"İstanbul","İzmir","Ankara","Bursa"}
                };
                dogrular = new string[]
                {
                    "23.5",
                    "Nil",
                    "Asya",
                    "Everest",
                    "Türkiye",
                    "Ege",
                    "7",
                    "Van",
                    "Antarktika",
                    "İzmir"
                };
            }
            else if( kategori == "karisik")
            {
                sorular = new string[]
                {
                    "Futbolda bir takım sahaya kaç oyuncuyla çıkar?",
                   "Basketbolda üç sayı çizgisinin dışından atılan başarılı şut kaç sayı kazandırır?",
                   "Olimpiyat halkaları kaç tanedir?",
                   "Voleybolda bir takım sahada kaç oyuncuyla oynar?",
                   "FIFA Dünya Kupası hangi spor dalına aittir?",
                   "Hangi spor dalında 'ace' terimi kullanılır?",
                   "NBA hangi spor ligiyle ilgilidir?",
                   "Sarı kart hangi spor dalında kullanılır?",
                   "İstanbul'un Fethi hangi yılda gercekleşmiştir?",
                    "Türkiye Cumhuriyeti'nin ilanı hangi tarihte gerçekleşmiştir?",
                    "Malazgirt Meydan Muharebesi hangi devletler arasında yapılmıştır?",
                    "Birinci Dünya Savaşı hangi yılda başlamıştır?",
                    "Kurtuluş Savaşı hangi tarihte başlamıştır?",
                    "Fransız Devrimi hangi yılda gerçekleşmiştir?",
                    "Hangi uygarlık piramitleriyle bilinir?",
                    "Amerika kıtasına ulaşan kaşif kimdir?",
                    "Dünyanın etrafında dönen doğal uydu hangisidir?",
                    "İnsan vücudundaki en büyük organ hangisidir?",
                    "Bitkiler kendi besinlerini üretirken hangi işlemi yapar",
                    "Güneş Sistemi'ndeki en büyük gezegen hangisidir?",
                    "Elektriği iyi ileten maddelere ne ad verilir?",
                    "İnsanlar hangi gazı soluyarak hayatta kalır?",
                    "Atomun merkezine ne ad verilir?",
                    "Ses boşlukta nasıl yayılır?",
                    "Türkiye'nin başkenti neresidir?",
                    "Dünyanın en büyük okyanusu hangisidir?",
                    "Bir yılda kaç ay 28 gün içerir?",
                    "Ay'a ilk ayak basan kişi kimdir?",
                    "Hangi gezegen 'Kızıl Gezegen' olarak bilinir?",
                    "Dünya üzerinde en çok konuşulan ana dil hangisidir?",
                    "Hangi hayvan memeli sınıfında değildir?",
                    "Türkiye'nin en uzun nehri hangisidir?",
                    "Dünya’nın ekseninin eğikliği kaç derecedir?",
                    "Dünyanın en uzun nehri hangisidir?",
                    "Hangi kıta en büyük yüzölçümüne sahiptir?",
                    "Dünyanın en yüksek dağı hangisidir?",
                    "Hangi ülke iki kıta arasında yer alır?",
                    "Türkiye'nin batısında hangi deniz bulunur?",
                    "Dünya'da kaç tane kıta vardır?",
                    "Türkiye'nin en büyük gölü hangisidir?",
                    "Futbolda bir maçta hat-trick yapmak ne anlama gelir?",
                    "Teniste maçın başlangıç vuruşuna ne denir?",
                    "Çanakkale Savaşı hangi savaş sırasında gerçekleşmiştir?",
                    "Osmanlı Devleti'nin ilk padişahı kimdir?",
                    "İnsan vücudunda oksijen taşıyan hücreler hangileridir?",
                    "Metal ve ametal madde arasında hangi tür bağ oluşur?",
                    "Google hangi alanda faaliyet göstermektedir?",
                    "The Matrix filmi hangi türdedir?",
                    "Ekvator çizgisi hangi kıtadan geçmez?",
                    "Türkiye'de nüfusu en fazla olan 3. şehir hangisidir?"


                };
                siklar = new string[,]
                {
                    {"9","10","11","12"},
                    {"2","3","4","5" },
                    {"4","5","6","7" },
                    {"5","6","7","8"},
                    {"Basketbol","Tenis","Futbol","Voleybol"},
                    {"Güreş","Futbol","Boks","Tenis"},
                    {"Basketbol","Futbol","Beyzbol","Yüzme"},
                    {"Futbol","Tenis","Basketbol","Atletizm"},
                    {"1451","1452","1453","1454"},
                    {"23 Nisan 1920","19 Mayıs 1919","29 Ekim 1923","30 Ağustos 1922"},
                    {"Osmanlı-Bizans","Selçuklu-Bizans","Osmanlı-Selçuklu","Roma-Pers"},
                    {"1912","1913","1914","1915"},
                    {"19 Mayıs 1919","29 Ekim 1923","23 Nisan 1920","30 Ağustos 1922"},
                    {"1776","1789","1804","1812"},
                    {"Roma","Yunan","Çin","Mısır"},
                    {"Marco Polo","Vasco da Gama","Kristof Kolomb","Ferdinand Magellan"},
                    {"Güneş","Mars","Ay","Venüs"},
                    {"Kalp","Deri","Akciğer","Karaciğer"},
                    {"Fotosentez","Solunum","Sindirim","Fermantasyon"},
                    {"Venüs","Mars","Jüpiter","Satürn"},
                    {"Yalıtkan","Gaz","İletken","Yarı iletken"},
                    {"Karbondioksit","Oksijen","Hidrojen","Azot"},
                    {"Çekirdek","Elektron","Proton","Yörünge"},
                    {"Hızlı yayılır","Yavaş yayılır","Yayılmaz","Işık hızında yayılır"},
                    {"İstanbul","Ankara","Mersin","Bursa"},
                    {"Atlas","Hint","Pasifik","Arktik"},
                    {"1","2","6","12"},
                    {"Yuri Gagarin","Neil Armstrong","Buzz Aldrin","Alper Gezeravcı"},
                    {"Venüs","Mars","Satürn","Jüpiter"},
                    {"İngilizce","İspanyolca","Mandarin Çincesi","Türkçe"},
                    {"Yunus","Yarasa","Penguen","Balina"},
                    {"Fırat","Dicle","Kızılırmak","Sakarya"},
                    {"10","15","23.5","27"},
                    {"Amazon","Nil","Mississippi","Fırat"},
                    {"Avrupa","Asya","Afrika","Kuzey Amerika" },
                    {"Ağrı","Everest","Elbruz","Palandöken" },
                    {"Almanya","Hindistan","Japonya","Türkiye" },
                    {"Karadeniz","Akdeniz","Ege","Marmara" },
                    {"3","5","7","9" },
                    {"Tuz","Beyşehir","Eğirdir","Van" },
                    {"3 asist yapmak","3 gol atmak","3 penaltı kaçırmak","3 sarı kart görmek"},
                    {"Servis","Şut","Pas","Blok"},
                    {"Balkan Savaşları","1.Dünya Savaşı","2.Dünya Savaşı","Kurtuluş Savaşı"},
                    {"Orhan Gazi","Yıldırım Beyazıd","Osman Gazi","Fatih Sultan Mehmet"},
                    {"Beyaz kan hücreleri","Sinir hücreleri","Alyuvarlar","Kas hücreleri"},
                    {"İyonik bağ","Metalik bağ","Oluşmaz","Hidrojen bağı"},
                    {"Otomotiv","Teknoloji","Tekstil","Gıda"},
                    {"Komedi","Romantik","Bilim kurgu","Belgesel"},
                    {"Afrika","Asya","Güney Amerika","Antarktika"},
                    {"İstanbul","İzmir","Ankara","Bursa"}

                };
                dogrular = new string[]
                {
                    "11",
                    "3",
                    "5",
                    "6",
                    "Futbol",
                    "Tenis",
                    "Basketbol",
                    "Futbol",
                    "1453",
                    "29 Ekim 1923",
                    "Selçuklu-Bizans",
                    "1914",
                    "19 Mayıs 1919",
                    "1789",
                    "Mısır",
                    "Kristof Kolomb",
                    "Ay",
                    "Deri",
                    "Fotosentez",
                    "Jüpiter",
                    "İletken",
                    "Oksijen",
                    "Çekirdek",
                    "Yayılmaz",
                    "Ankara",
                    "Pasifik",
                    "12",
                    "Neil Armstrong",
                    "Mars",
                    "Mandarin Çincesi",
                    "Penguen",
                    "Kızılırmak",
                    "23.5",
                    "Nil",
                    "Asya",
                    "Everest",
                    "Türkiye",
                    "Ege",
                    "7",
                    "Van",
                    "3 gol atmak",
                    "Servis",
                    "1.Dünya Savaşı",
                    "Osman Gazi",
                    "Alyuvarlar",
                    "İyonik bağ",
                    "Teknoloji",
                    "Bilim kurgu",
                    "Antarktika",
                    "İzmir"
                };
            }
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            button1.Text = "Başlat";
            button6.Enabled = false;
            a = Convert.ToInt32(label6.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Visible = false;
            timer1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            richTextBox1.Visible = true;
            button2.Visible = true;
            button3.Visible = true;
            button4.Visible = true;
            button5.Visible = true;
            label8.Visible = true;
            label9.Visible = true;
            label5.Visible = true;
            label6.Visible = true;
            
                      
            
        }
        //stringlerden soruları alıp bize veriyor
        void SoruGoster()
        {
            do
            {
                aktifSoru = rnd.Next(sorular.Length);
            }while(sorulanSorular.Contains(aktifSoru));
            sorulanSorular.Add(aktifSoru);
            richTextBox1.Text = sorular[aktifSoru];
            button2.Text = siklar[aktifSoru, 0];
            button3.Text = siklar[aktifSoru, 1];
            button4.Text = siklar[aktifSoru, 2];
            button5.Text = siklar[aktifSoru, 3];
        }

        private void button2_Click(object sender, EventArgs e)
        {
            a++;
            label6.Text = a.ToString();
            secilen = button2.Text;
            if (secilen == dogrular[aktifSoru])
            {
                dogru = dogru + 1;
                label3.Text=dogru.ToString();
            }
            else
            {
                yanlis= yanlis + 1;
                label4.Text=yanlis.ToString();
            }
            if (soruNo < sorular.Length - 1)
            {
                soruNo++;
                SoruGoster();
            }
            else
            {
                timer1.Enabled = false;
                MessageBox.Show("Quiz bitti");
                button2.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                richTextBox1.Visible = false;
                button2.Visible = false;
                button3.Visible = false;
                button4.Visible = false;
                button5.Visible = false;
                button6.Visible = true;
                button6.Enabled = true;
                a--;
                label6.Text = a.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            a++;
            label6.Text = a.ToString();
            secilen = button3.Text;
            if (secilen == dogrular[aktifSoru])
            {
                dogru = dogru + 1;
                label3.Text = dogru.ToString();
            }
            else
            {
                yanlis = yanlis + 1;
                label4.Text = yanlis.ToString();
            }
            if (soruNo < sorular.Length - 1)
            {
                soruNo++;
                SoruGoster();
            }
            else
            {
                timer1.Enabled = false;
                MessageBox.Show("Quiz bitti");
                button2.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                richTextBox1.Visible = false;
                button2.Visible = false;
                button3.Visible = false;
                button4.Visible = false;
                button5.Visible = false;
                button6.Visible = true;
                button6.Enabled = true;
                a--;
                label6.Text = a.ToString();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            a++;
            label6.Text = a.ToString();
            secilen = button4.Text;
            if (secilen == dogrular[aktifSoru])
            {
                dogru = dogru + 1;
                label3.Text = dogru.ToString();
            }
            else
            {
                yanlis = yanlis + 1;
                label4.Text = yanlis.ToString();
            }
            if (soruNo < sorular.Length - 1)
            {
                soruNo++;
                SoruGoster();
            }
            else
            {
                timer1.Enabled = false;
                MessageBox.Show("Quiz bitti");
                button2.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                richTextBox1.Visible = false;
                button2.Visible = false;
                button3.Visible = false;
                button4.Visible = false;
                button5.Visible = false;
                button6.Visible = true;
                button6.Enabled = true;
                a--;
                label6.Text = a.ToString();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            a++;
            label6.Text = a.ToString();
            secilen = button5.Text;
            if (secilen == dogrular[aktifSoru])
            {
                dogru = dogru + 1;
                label3.Text = dogru.ToString();
            }
            else
            {
                yanlis = yanlis + 1;
                label4.Text = yanlis.ToString();
            }
            if (soruNo < sorular.Length - 1)
            {
                soruNo++;
                SoruGoster();
            }
            else
            {
                timer1.Enabled = false;
                MessageBox.Show("Quiz bitti");
                button2.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                richTextBox1.Visible = false;
                button2.Visible = false;
                button3.Visible = false;
                button4.Visible = false;
                button5.Visible = false;
                button6.Visible = true;
                button6.Enabled = true;
                a--;
                label6.Text = a.ToString();
            }
        }

       

        private void button6_Click(object sender, EventArgs e)
        {
            Form4 skor = new Form4();
            skor.label3.Text = this.label3.Text;
            skor.label4.Text = this.label4.Text;
            skor.Show();
            this.Hide();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            sure=Convert.ToInt32(label8.Text);
            sure--;
            label8.Text= sure.ToString();
            if (Convert.ToInt32(label8.Text) == 0)
            {
                button1.Enabled = false;
                button1.Visible = false;

                button2.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
                button5.Enabled = false;
                richTextBox1.Visible = false;
                button2.Visible = false;
                button3.Visible = false;
                button4.Visible = false;
                button5.Visible = false;
                timer1.Enabled = false;
                button6.Enabled = true;
                button6.Visible = true;
                MessageBox.Show("Süreniz doldu");
            }
        }
    }
}
