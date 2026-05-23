using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.DataVisualization.Charting;

namespace kalkulatorOFN
{
    class Wykres
    {
        public void czyscWykres(Chart wykres)
        {
            while (wykres.Series.Count > 0) { wykres.Series.RemoveAt(0); }
        }

        public void rysujWykres(decimal l1,decimal l2, decimal l3, decimal l4, Chart wykres, string nazwa, Color kolor, string skierowanie, decimal poczatekPrzedzialu,
            decimal koniecPrzedzialu)
        {
            wykres.ChartAreas[0].AxisX.Minimum = Decimal.ToDouble(poczatekPrzedzialu)-1;
            wykres.ChartAreas[0].AxisX.Maximum = Decimal.ToDouble(koniecPrzedzialu)+1;

            wykres.ChartAreas[0].AxisY.Minimum = 0;
            wykres.ChartAreas[0].AxisY.Maximum = 1;

            wykres.ChartAreas[0].AxisX.Interval = 1;
            wykres.ChartAreas[0].AxisY.Interval = 1;

            wykres.Series.Add(nazwa);
            wykres.Series[nazwa].CustomProperties = "IsXAxisQuantitative=True";
            wykres.Series[nazwa].ChartType = SeriesChartType.Line;
            wykres.Series[nazwa].BorderWidth = 5;
            wykres.Series[nazwa].Color = kolor;

            wykres.Series.Add(skierowanie);
            wykres.Series[skierowanie].CustomProperties = "IsXAxisQuantitative=True";
            wykres.Series[skierowanie].ChartType = SeriesChartType.Point;
            wykres.Series[skierowanie].MarkerSize = 20;
            wykres.Series[skierowanie].Color = kolor;

            wykres.Series[skierowanie].Points.AddXY(l1, 0);
            wykres.Series[nazwa].Points.AddXY(l1, 0);
            wykres.Series[nazwa].Points.AddXY(l2, 1);
            wykres.Series[nazwa].Points.AddXY(l3, 1);
            wykres.Series[nazwa].Points.AddXY(l4, 0);

            //wykres.Series["Wynik"].Points[1].MarkerStyle = MarkerStyle.Triangle;
        }

        public void rysujWykresSpecjalny(decimal l1, decimal l2, decimal l3, decimal l4, Chart wykres, string nazwa, Color kolor, string skierowanie,
            List<decimal> mnozenieWynikx, List<decimal> mnozenieWyniky, List<decimal> mnozenieWynikx2, List<decimal> mnozenieWyniky2, decimal poczatekPrzedzialu,
            decimal koniecPrzedzialu, int pointNum)
        {
            wykres.ChartAreas[0].AxisX.Minimum = Decimal.ToDouble(poczatekPrzedzialu)-1;
            wykres.ChartAreas[0].AxisX.Maximum = Decimal.ToDouble(koniecPrzedzialu)+1;

            wykres.ChartAreas[0].AxisY.Minimum = 0;
            wykres.ChartAreas[0].AxisY.Maximum = 1;

            wykres.Series.Add(nazwa);
            wykres.Series[nazwa].CustomProperties = "IsXAxisQuantitative=True";
            wykres.Series[nazwa].ChartType = SeriesChartType.Spline;
            wykres.Series[nazwa].BorderWidth = 5;
            wykres.Series[nazwa].Color = kolor;

            wykres.Series.Add(skierowanie);
            wykres.Series[skierowanie].CustomProperties = "IsXAxisQuantitative=True";
            wykres.Series[skierowanie].ChartType = SeriesChartType.Point;
            wykres.Series[skierowanie].MarkerSize = 20;
            wykres.Series[skierowanie].Color = kolor;

            wykres.Series[nazwa].Points.AddXY(l1, 0);
            wykres.Series[skierowanie].Points.AddXY(l1, 0);
            for (int i=0; i<pointNum; i++)
            {
                wykres.Series[nazwa].Points.AddXY(mnozenieWynikx[i], mnozenieWyniky[i]);
            }
            wykres.Series[nazwa].Points.AddXY(l2, 1);

            wykres.Series.Add("liniaprosta");
            wykres.Series["liniaprosta"].CustomProperties = "IsXAxisQuantitative=True";
            wykres.Series["liniaprosta"].ChartType = SeriesChartType.Line;
            wykres.Series["liniaprosta"].BorderWidth = 5;
            wykres.Series["liniaprosta"].Color = kolor;
            wykres.Series["liniaprosta"].IsVisibleInLegend = false;
            wykres.Series["liniaprosta"].Points.AddXY(l2, 1);
            wykres.Series["liniaprosta"].Points.AddXY(l3, 1);


            wykres.Series.Add("nowa");
            wykres.Series["nowa"].CustomProperties = "IsXAxisQuantitative=True";
            wykres.Series["nowa"].ChartType = SeriesChartType.Spline;
            wykres.Series["nowa"].BorderWidth = 5;
            wykres.Series["nowa"].Color = kolor;
            wykres.Series["nowa"].IsVisibleInLegend = false;

            wykres.Series["nowa"].Points.AddXY(l3, 1);
            for (int i = 0; i < pointNum; i++)
            {
                wykres.Series["nowa"].Points.AddXY(mnozenieWynikx2[i], mnozenieWyniky2[i]);
            }

            wykres.Series["nowa"].Points.AddXY(l4, 0);
        }

    }
}
