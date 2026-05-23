using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kalkulatorOFN
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Wykres wykresObsluga = new Wykres();
        Operacje liczbaApodzial = new Operacje();
        Operacje liczbaBpodzial = new Operacje();
        Operacje liczbaApodzial2 = new Operacje();
        Operacje liczbaBpodzial2 = new Operacje();
        Operacje operacjeObsluga = new Operacje();

        private void Form1_Load(object sender, EventArgs e)
        {
            wynik_1.Text = "";
            wynik_2.Text = "";
            wynik_3.Text = "";
            wynik_4.Text = "";
        }

        private void AplusB_Click(object sender, EventArgs e)
        {
            wykresObsluga.czyscWykres(wykres);

            decimal wynik1, wynik2, wynik3, wynik4;
            wynik1 = liczbaA_1.Value + liczbaB_1.Value;
            wynik2 = liczbaA_2.Value + liczbaB_2.Value;
            wynik3 = liczbaA_3.Value + liczbaB_3.Value;
            wynik4 = liczbaA_4.Value + liczbaB_4.Value;

            wynik_1.Text = wynik1.ToString();
            wynik_2.Text = wynik2.ToString();
            wynik_3.Text = wynik3.ToString();
            wynik_4.Text = wynik4.ToString();

            decimal koniecPrzedzialu = operacjeObsluga.najwiekszy(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value, liczbaB_1.Value, liczbaB_2.Value,
                liczbaB_3.Value, liczbaB_4.Value, wynik1, wynik2, wynik3, wynik4);

            decimal poczatekPrzedzialu = operacjeObsluga.najmniejszy(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value, liczbaB_1.Value, liczbaB_2.Value,
                liczbaB_3.Value, liczbaB_4.Value, wynik1, wynik2, wynik3, wynik4);

            wykresObsluga.rysujWykres(liczbaA_1.Value,liczbaA_2.Value,liczbaA_3.Value,liczbaA_4.Value,wykres,"liczba A",Color.Blue,"skierowanie A",poczatekPrzedzialu,
                koniecPrzedzialu);
            wykresObsluga.rysujWykres(liczbaB_1.Value, liczbaB_2.Value, liczbaB_3.Value, liczbaB_4.Value, wykres, "liczba B",Color.Green, "skierowanie B",poczatekPrzedzialu,
                koniecPrzedzialu);
            wykresObsluga.rysujWykres(wynik1, wynik2, wynik3, wynik4, wykres, "wynik",Color.Red, "skierowanie wyniku",poczatekPrzedzialu,koniecPrzedzialu);
        }

        private void ArazyB_Click(object sender, EventArgs e)
        {
            wykresObsluga.czyscWykres(wykres);

            decimal wynik1, wynik2, wynik3, wynik4;
            wynik1 = liczbaA_1.Value * liczbaB_1.Value;
            wynik2 = liczbaA_2.Value * liczbaB_2.Value;
            wynik3 = liczbaA_3.Value * liczbaB_3.Value;
            wynik4 = liczbaA_4.Value * liczbaB_4.Value;

            wynik_1.Text = wynik1.ToString();
            wynik_2.Text = wynik2.ToString();
            wynik_3.Text = wynik3.ToString();
            wynik_4.Text = wynik4.ToString();

            liczbaApodzial.podzielWektor(liczbaA_1.Value,0,liczbaA_2.Value,1);
            liczbaBpodzial.podzielWektor(liczbaB_1.Value, 0, liczbaB_2.Value, 1);

            liczbaApodzial2.podzielWektor(liczbaA_3.Value, 1, liczbaA_4.Value, 0);
            liczbaBpodzial2.podzielWektor(liczbaB_3.Value, 1, liczbaB_4.Value, 0);

            List<decimal> mnozenieWynikx = new List<decimal>();
            List<decimal> mnozenieWyniky = new List<decimal>();

            List<decimal> mnozenieWynikx2 = new List<decimal>();
            List<decimal> mnozenieWyniky2 = new List<decimal>();

            mnozenieWynikx = operacjeObsluga.mnozenie(liczbaApodzial.listX, liczbaBpodzial.listX);
            mnozenieWyniky = operacjeObsluga.mnozenie(liczbaApodzial.listY, liczbaBpodzial.listY);
            mnozenieWynikx2 = operacjeObsluga.mnozenie(liczbaApodzial2.listX, liczbaBpodzial2.listX);
            mnozenieWyniky2 = operacjeObsluga.mnozenie(liczbaApodzial2.listY, liczbaBpodzial2.listY);

            decimal koniecPrzedzialu = operacjeObsluga.najwiekszy(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value, liczbaB_1.Value, liczbaB_2.Value,
                liczbaB_3.Value, liczbaB_4.Value, wynik1, wynik2, wynik3, wynik4);

            decimal poczatekPrzedzialu = operacjeObsluga.najmniejszy(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value, liczbaB_1.Value, liczbaB_2.Value,
                liczbaB_3.Value, liczbaB_4.Value, wynik1, wynik2, wynik3, wynik4);


            wykresObsluga.rysujWykres(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value, wykres, "liczba A", Color.Blue, "skierowanie A",poczatekPrzedzialu,
                koniecPrzedzialu);
            wykresObsluga.rysujWykres(liczbaB_1.Value, liczbaB_2.Value, liczbaB_3.Value, liczbaB_4.Value, wykres, "liczba B", Color.Green, "skierowanie B",poczatekPrzedzialu,
                koniecPrzedzialu);


            wykresObsluga.rysujWykresSpecjalny(wynik1, wynik2, wynik3, wynik4, wykres, "wynik", Color.Red, "skierowanie wyniku",mnozenieWynikx,mnozenieWyniky, mnozenieWynikx2,
                mnozenieWyniky2,poczatekPrzedzialu,koniecPrzedzialu,operacjeObsluga.pointNum);
        }

        private void AminusB_Click(object sender, EventArgs e)
        {
            wykresObsluga.czyscWykres(wykres);

            decimal wynik1, wynik2, wynik3, wynik4;
            wynik1 = liczbaA_1.Value - liczbaB_1.Value;
            wynik2 = liczbaA_2.Value - liczbaB_2.Value;
            wynik3 = liczbaA_3.Value - liczbaB_3.Value;
            wynik4 = liczbaA_4.Value - liczbaB_4.Value;

            wynik_1.Text = wynik1.ToString();
            wynik_2.Text = wynik2.ToString();
            wynik_3.Text = wynik3.ToString();
            wynik_4.Text = wynik4.ToString();

            decimal koniecPrzedzialu = operacjeObsluga.najwiekszy(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value, liczbaB_1.Value, liczbaB_2.Value,
                liczbaB_3.Value, liczbaB_4.Value, wynik1, wynik2, wynik3, wynik4);

            decimal poczatekPrzedzialu = operacjeObsluga.najmniejszy(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value, liczbaB_1.Value, liczbaB_2.Value,
                liczbaB_3.Value, liczbaB_4.Value, wynik1, wynik2, wynik3, wynik4);

            wykresObsluga.rysujWykres(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value, wykres, "liczba A", Color.Blue, "skierowanie A",poczatekPrzedzialu,
                koniecPrzedzialu);
            wykresObsluga.rysujWykres(liczbaB_1.Value, liczbaB_2.Value, liczbaB_3.Value, liczbaB_4.Value, wykres, "liczba B", Color.Green, "skierowanie B", poczatekPrzedzialu,
                koniecPrzedzialu);
            wykresObsluga.rysujWykres(wynik1, wynik2, wynik3, wynik4, wykres, "wynik", Color.Red, "skierowanie wyniku", poczatekPrzedzialu,
                koniecPrzedzialu);
        }

        private void Arazyn_Click(object sender, EventArgs e)
        {
            wykresObsluga.czyscWykres(wykres);

            decimal wynik1, wynik2, wynik3, wynik4;
            wynik1 = liczbaA_1.Value * liczban.Value;
            wynik2 = liczbaA_2.Value * liczban.Value;
            wynik3 = liczbaA_3.Value * liczban.Value;
            wynik4 = liczbaA_4.Value * liczban.Value;

            wynik_1.Text = wynik1.ToString();
            wynik_2.Text = wynik2.ToString();
            wynik_3.Text = wynik3.ToString();
            wynik_4.Text = wynik4.ToString();

            decimal koniecPrzedzialu = operacjeObsluga.najwiekszy(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value,wynik1, wynik2, wynik3, wynik4);

            decimal poczatekPrzedzialu = operacjeObsluga.najmniejszy(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value, wynik1, wynik2, wynik3, wynik4);

            wykresObsluga.rysujWykres(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value, wykres, "liczba A", Color.Blue, "skierowanie A",poczatekPrzedzialu,
                koniecPrzedzialu);
            wykresObsluga.rysujWykres(wynik1, wynik2, wynik3, wynik4, wykres, "wynik", Color.Red, "skierowanie wyniku",poczatekPrzedzialu,koniecPrzedzialu);
        }

        private void Aprzezn_Click(object sender, EventArgs e)
        {
            wykresObsluga.czyscWykres(wykres);

            if (liczban.Value == 0)
                MessageBox.Show("Niepoprawna liczba n, nie dzieli się przez zero.");
            else
            {

                decimal wynik1, wynik2, wynik3, wynik4;
                wynik1 = liczbaA_1.Value / liczban.Value;
                wynik2 = liczbaA_2.Value / liczban.Value;
                wynik3 = liczbaA_3.Value / liczban.Value;
                wynik4 = liczbaA_4.Value / liczban.Value;

                wynik_1.Text = Decimal.Round(wynik1,2).ToString();
                wynik_2.Text = Decimal.Round(wynik2,2).ToString();
                wynik_3.Text = Decimal.Round(wynik3,2).ToString();
                wynik_4.Text = Decimal.Round(wynik4,2).ToString();

                decimal koniecPrzedzialu = operacjeObsluga.najwiekszy(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value, wynik1, wynik2, wynik3, wynik4);

                decimal poczatekPrzedzialu = operacjeObsluga.najmniejszy(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value, wynik1, wynik2, wynik3, wynik4);
                wykresObsluga.rysujWykres(liczbaA_1.Value, liczbaA_2.Value, liczbaA_3.Value, liczbaA_4.Value, wykres, "liczba A", Color.Blue, "skierowanie A",poczatekPrzedzialu,
                    koniecPrzedzialu);
                wykresObsluga.rysujWykres(wynik1, wynik2, wynik3, wynik4, wykres, "wynik", Color.Red, "skierowanie wyniku",poczatekPrzedzialu,koniecPrzedzialu);
            }

        }
    }
}
