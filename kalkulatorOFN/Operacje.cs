using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kalkulatorOFN
{
    class Operacje
    {
        public List<decimal> listX = new List<decimal>();
        public List<decimal> listY = new List<decimal>();
        public int pointNum = 50;
        public void podzielWektor(decimal x1, decimal y1, decimal x2,decimal y2)
        {
            var diff_X = x2 - x1;
            var diff_Y = y2 - y1;
            //int pointNum = 50;

            var interval_X = diff_X / (pointNum + 1);
            var interval_Y = diff_Y / (pointNum + 1);

            List<decimal> listX = new List<decimal>();
            List<decimal> listY = new List<decimal>();
            for (int i = 1; i <= pointNum; i++)
            {
                listX.Add(x1 + interval_X * i);
                listY.Add(y1 + interval_Y * i);
            }
            this.listX = listX;
            this.listY = listY;
        }

        public List<decimal> mnozenie(List<decimal> listaAx, List<decimal> listaBx)
        {
            List<decimal> temp = new List<decimal>();
            decimal pomocnicza = 0;
            for(int i=0; i<pointNum; i++)
            {
                pomocnicza=listaAx[i] * listaBx[i];
                temp.Add(pomocnicza);
            }
            return temp;
        }

        public decimal najwiekszy(decimal A1, decimal A2, decimal A3, decimal A4, decimal B1, decimal B2, decimal B3, decimal B4, decimal wynik1, decimal wynik2, 
            decimal wynik3, decimal wynik4)
        {
            decimal max = 0;
            List<decimal> lista = new List<decimal>();
            lista.Add(A1);
            lista.Add(A2);
            lista.Add(A3);
            lista.Add(A4);
            lista.Add(B1);
            lista.Add(B2);
            lista.Add(B3);
            lista.Add(B4);
            lista.Add(wynik1);
            lista.Add(wynik2);
            lista.Add(wynik3);
            lista.Add(wynik4);
            max = lista.Max();
            return max;
        }

        public decimal najwiekszy(decimal A1, decimal A2, decimal A3, decimal A4, decimal wynik1, decimal wynik2,
    decimal wynik3, decimal wynik4)
        {
            decimal max = 0;
            List<decimal> lista = new List<decimal>();
            lista.Add(A1);
            lista.Add(A2);
            lista.Add(A3);
            lista.Add(A4);
            lista.Add(wynik1);
            lista.Add(wynik2);
            lista.Add(wynik3);
            lista.Add(wynik4);
            max = lista.Max();
            return max;
        }

        public decimal najmniejszy(decimal A1, decimal A2, decimal A3, decimal A4, decimal B1, decimal B2, decimal B3, decimal B4, decimal wynik1, decimal wynik2,
    decimal wynik3, decimal wynik4)
        {
            decimal min = 0;
            List<decimal> lista = new List<decimal>();
            lista.Add(A1);
            lista.Add(A2);
            lista.Add(A3);
            lista.Add(A4);
            lista.Add(B1);
            lista.Add(B2);
            lista.Add(B3);
            lista.Add(B4);
            lista.Add(wynik1);
            lista.Add(wynik2);
            lista.Add(wynik3);
            lista.Add(wynik4);
            min = lista.Min();
            return min;
        }

        public decimal najmniejszy(decimal A1, decimal A2, decimal A3, decimal A4, decimal wynik1, decimal wynik2,
    decimal wynik3, decimal wynik4)
        {
            decimal min = 0;
            List<decimal> lista = new List<decimal>();
            lista.Add(A1);
            lista.Add(A2);
            lista.Add(A3);
            lista.Add(A4);
            lista.Add(wynik1);
            lista.Add(wynik2);
            lista.Add(wynik3);
            lista.Add(wynik4);
            min = lista.Min();
            return min;
        }

        public void wzorFunkji(decimal x1, decimal y1, decimal x2, decimal y2)
        {
            decimal a, b;
            a = (y2 - y1) / (x2 - x1);
            b = y1 - a * x1;

        }
    }
}
