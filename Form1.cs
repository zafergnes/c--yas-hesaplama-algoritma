using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Yaş_Hesaplama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DateTime guncelTarih = DateTime.Now;
            string buGun = guncelTarih.Day.ToString();
            string buAy = guncelTarih.Month.ToString();
            string buYıl = guncelTarih.Year.ToString();

            lbl_Guncel_Tarih.Text ="TARİH : " + buGun + "." + buAy + "." + buYıl;
        }

        private void btn_Hesapla_Click(object sender, EventArgs e)
        {
            if(txt_Gun.Text=="" || txt_Ay.Text=="" || txt_Yil.Text == "")
            {
                MessageBox.Show("Lütfen Alanları Doldurunuz.","Uyarı",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }

            int Dgun=Convert.ToInt32(txt_Gun.Text);
            int D_ay=Convert.ToInt32(txt_Ay.Text);
            int Dyil=Convert.ToInt32(txt_Yil.Text);

            DateTime guncelTarih = DateTime.Now;
            int buGun = guncelTarih.Day;
            int buAy = guncelTarih.Month;
            int buYıl = guncelTarih.Year;

            int farkyil = 0;
            int farkay = 0;
            int farkgun = 0;

            if (buYıl >= Dyil)
            {
                farkyil = buYıl - Dyil;
            }

            if(buAy > D_ay)
            {
                farkay = buAy - D_ay;
                //GÜN HESABI
                if(buGun == Dgun) 
                    { farkgun = 0; }
                else if(buGun > Dgun)
                    { farkgun = buGun - Dgun; }
                else if (buGun < Dgun)
                {
                    farkgun = 30 + (buGun-Dgun);
                    farkay--;
                }

            }
            else if(buAy == D_ay)
            {
                farkay = 0;
                //GÜN HESABI
                if (buGun == Dgun)
                { farkgun = 0; }
                else if (buGun > D_ay)
                { farkgun = buGun - Dgun; }
                else if (buAy < D_ay)
                {
                    farkgun = 30 + (buGun - Dgun);
                    farkay--;
                }
            }
            else if(buAy < D_ay)
            {
                farkyil = buYıl - Dyil - 1 ;
                farkay=buAy;
                //GÜN HESABI
                if (buGun == Dgun)
                { farkgun = 0; }
                else if (buGun > D_ay)
                { farkgun = buGun - Dgun; }
                else if (buAy < D_ay)
                {
                    farkgun = 30 + (buGun - Dgun);
                    farkay--;
                }
            }

            MessageBox.Show(farkyil + "." + farkay + "." + farkgun + " " + " Süredir Yaşıyorsunuz");
        }
    }
}
