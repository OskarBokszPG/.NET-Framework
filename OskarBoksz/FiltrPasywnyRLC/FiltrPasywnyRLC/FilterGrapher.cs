using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Controls;
using System.Windows.Media;

namespace FiltrPasywnyRLC
{
    internal class FilterGrapher
    {
        public void WaveGrapher(Chart chart, List<FilterResults> results, CheckBox[] chkArray, Button[] btnArray)
        {
            // Walidacja danych wejściowych
            if (results == null || results.Count == 0)
            {
                throw new ArgumentException("Lista wyników jest pusta lub null");
            }

            // Czyszczenie poprzednich danych
            chart.Series.Clear();
            chart.Legends.Clear();

            // Konfiguracja legendy
            Legend myLegend = new Legend("myLegend");
            myLegend.Docking = Docking.Top;
            myLegend.Font = new Font("Times New Roman", 14);
            chart.Legends.Add(myLegend);

            // Konfiguracja osi X
            chart.ChartAreas["WaveArea"].AxisX.Title = "Frequency [Hz]";
            chart.ChartAreas["WaveArea"].AxisX.LabelStyle.Format = "0";
            chart.ChartAreas["WaveArea"].AxisX.LabelStyle.Font = new Font("Times New Roman", 14);
            chart.ChartAreas["WaveArea"].AxisX.TitleFont = new Font("Times New Roman", 16);
            chart.ChartAreas["WaveArea"].AxisX.Minimum = results.First().Frequency;
            chart.ChartAreas["WaveArea"].AxisX.Maximum = results.Last().Frequency;

            // Konfiguracja osi Y (Primary - Magnitude)
            chart.ChartAreas["WaveArea"].AxisY.Title = "Magnitude";
            chart.ChartAreas["WaveArea"].AxisY.LabelStyle.Format = "0.0";
            chart.ChartAreas["WaveArea"].AxisY.LabelStyle.Font = new Font("Times New Roman", 14);
            chart.ChartAreas["WaveArea"].AxisY.TitleFont = new Font("Times New Roman", 16);

            // Konfiguracja osi Y2 (Secondary - Phase)
            chart.ChartAreas["WaveArea"].AxisY2.Title = "Phase [°]";
            chart.ChartAreas["WaveArea"].AxisY2.LabelStyle.Format = "0.0";
            chart.ChartAreas["WaveArea"].AxisY2.LabelStyle.Font = new Font("Times New Roman", 14);
            chart.ChartAreas["WaveArea"].AxisY2.TitleFont = new Font("Times New Roman", 16);
            chart.ChartAreas["WaveArea"].AxisY2.Enabled = AxisEnabled.Auto;

            // Wykres Magnitude
            if (chkArray[0].IsChecked == true)
            {
                System.Drawing.Color magnitudeColor = System.Drawing.Color.Red; // Domyślny kolor
                
                // Pobierz kolor z przycisku, jeśli dostępny
                if (btnArray[0].Background is SolidColorBrush scb0)
                {
                    magnitudeColor = System.Drawing.Color.FromArgb(scb0.Color.A, scb0.Color.R, scb0.Color.G, scb0.Color.B);
                }

                chart.Series.Add("Magnitude");
                chart.Series["Magnitude"].Color = magnitudeColor; // Używamy koloru z przycisku
                chart.Series["Magnitude"].ChartType = SeriesChartType.Line;
                chart.Series["Magnitude"].YAxisType = AxisType.Primary;
                chart.Series["Magnitude"].BorderWidth = 2;

                foreach (var result in results)
                {
                    chart.Series["Magnitude"].Points.AddXY(result.Frequency, result.AmplSpectrum);
                }
            }

            // Wykres Phase
            if (chkArray[1].IsChecked == true)
            {
                System.Drawing.Color phaseColor = System.Drawing.Color.Blue; // Domyślny kolor
                
                // Pobierz kolor z przycisku, jeśli dostępny
                if (btnArray[1].Background is SolidColorBrush scb1)
                {
                    phaseColor = System.Drawing.Color.FromArgb(scb1.Color.A, scb1.Color.R, scb1.Color.G, scb1.Color.B);
                }

                chart.Series.Add("Phase");
                chart.Series["Phase"].Color = phaseColor; // Używamy koloru z przycisku
                chart.Series["Phase"].ChartType = SeriesChartType.Line;
                chart.Series["Phase"].YAxisType = AxisType.Secondary;
                chart.Series["Phase"].BorderWidth = 2;

                foreach (var result in results)
                {
                    chart.Series["Phase"].Points.AddXY(result.Frequency, result.PhaseSpectrum);
                }
            }
        }
    }
}