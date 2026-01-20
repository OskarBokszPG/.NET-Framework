using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using System.Windows.Forms.DataVisualization.Charting;
using System.Numerics;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Windows.Media.Media3D;
using System.Windows.Forms;

namespace FiltrPasywnyRLC
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Chart chart01;
        private FilterParams rlcParams;
        private List<FilterResults> rlcResults;
        private ContextMenu circuitcontextMenu = null;
        public MainWindow()
        {
            InitializeComponent();
            InitializeParameters();
            MenuItem paramMenuItem = new MenuItem();
            paramMenuItem.Header = "Parameters...";
            paramMenuItem.Click += filterParams_Click;
            MenuItem clearMenuItem = new MenuItem();
            clearMenuItem.Header = "Clear WaveForm";
            clearMenuItem.Click += ClearMenuItem_Click;

            circuitcontextMenu = new ContextMenu();
            circuitcontextMenu.Items.Add(paramMenuItem);
            circuitcontextMenu.Items.Add(clearMenuItem);
            this.circuitImage.ContextMenu = circuitcontextMenu;
        }

        private void InitializeParameters()
        {
            rlcParams = new FilterParams();
            rlcParams.Uin = 12.0;
            rlcParams.Fmin = 0.0;
            rlcParams.Fmax = 1000.0;
            rlcParams.R = 0.5;
            rlcParams.L = 0.001;
            rlcParams.C = 0.0005;
            rlcParams.Size = 2000;

            // Upewnij się, że te kontrolki istnieją w XAML i mają nadane x:Name
            this.txtMagnitude.Text = rlcParams.Uin.ToString();
            this.txtFreqMin.Text = rlcParams.Fmin.ToString();
            this.txtFreqMax.Text = rlcParams.Fmax.ToString(); // Poprawiono z Uin na Fmax
            this.txtResistance.Text = rlcParams.R.ToString();
            this.txtInductance.Text = rlcParams.L.ToString();
            this.txtCapacitance.Text = rlcParams.C.ToString();
            this.txtPoints.Text = rlcParams.Size.ToString(); // POPRAWKA: txtNumResults → txtPoints


        }

        private void ClearMenuItem_Click(object sender, RoutedEventArgs e)
        {
            chart01.Series.Clear();
            chart01.Titles.Clear();
            chart01.Legends.Clear();
        }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            chart01 = new Chart();
            wfHost.Child = chart01;
            chart01.ChartAreas.Add(new ChartArea("WaveArea"));
            chart01.ChartAreas[0].AxisX.ScaleView.Zoomable = true;
            chart01.ChartAreas[0].AxisY.ScaleView.Zoomable = true;
            chart01.ChartAreas[0].AxisY2.ScaleView.Zoomable = true;
            chart01.ChartAreas[0].CursorX.IsUserEnabled = true;
            chart01.ChartAreas[0].CursorY.IsUserEnabled = true;
            chart01.ChartAreas[0].CursorX.IsUserSelectionEnabled = true;
            chart01.ChartAreas[0].CursorY.IsUserSelectionEnabled = true;
            chart01.ChartAreas[0].CursorX.Interval = 0.1;
            chart01.ChartAreas[0].CursorY.Interval = 0.01;
            chart01.ChartAreas[0].AxisX.ScaleView.SmallScrollMinSize = 0.002;
            chart01.ChartAreas[0].AxisY.ScaleView.SmallScrollMinSize = 0.1;
            chart01.ChartAreas[0].AxisY2.ScaleView.SmallScrollMinSize = 0.1;
        }

        private void btnRun_Click(object sender, RoutedEventArgs e)
        {
            double value;

            if (!Double.TryParse(txtMagnitude.Text, out value))
            {
                MessageBox.Show("Błędna wartość amplitudy", "Parametry", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else { rlcParams.Uin = value; }

            if (!Double.TryParse(txtFreqMin.Text, out value))
            {
                MessageBox.Show("Błędna wartość częstotliwości min", "Parametry", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else { rlcParams.Fmin = value; }

            if (!Double.TryParse(txtFreqMax.Text, out value))
            {
                MessageBox.Show("Błędna wartość częstotliwości max", "Parametry", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else { rlcParams.Fmax = value; }

            if (!Double.TryParse(txtResistance.Text, out value))
            {
                MessageBox.Show("Błędna wartość rezystancji", "Parametry", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else { rlcParams.R = value; }

            if (!Double.TryParse(txtInductance.Text, out value))
            {
                MessageBox.Show("Błędna wartość induktancji", "Parametry", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else { rlcParams.L = value; }

            if (!Double.TryParse(txtCapacitance.Text, out value))
            {
                MessageBox.Show("Błędna wartość pojemności", "Parametry", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else { rlcParams.C = value; }

            int size;
            if (!Int32.TryParse(txtPoints.Text, out size)) // POPRAWKA: txtNumResults → txtPoints
            {
                MessageBox.Show("Błędna wartość rozmiaru tablicy", "Parametry", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else { rlcParams.Size = size; }

            Transmittance();

            if (rlcResults != null && rlcResults.Count > 0)
            {
                chart01.Series.Clear();
                chart01.Legends.Clear();
                chart01.Titles.Clear();

                CheckBox[] chkArray = { this.chkMagnitude, this.chkPhase };
                Button[] btnArray = { this.btnMagnitude, this.btnPhase };

                // Używamy FilterGrapher zamiast własnej logiki
                FilterGrapher grapher = new FilterGrapher();
                grapher.WaveGrapher(chart01, rlcResults, chkArray, btnArray);
            }
        }

        private void Transmittance()
        {
            rlcResults = new List<FilterResults>();
            Complex Z1;
            Complex Z2;
            Complex Z3;

            double f = rlcParams.Fmin;
            double df = (rlcParams.Fmax - rlcParams.Fmin) / (rlcParams.Size - 1);
            double omega = 0;

            for (int i = 0; i < rlcParams.Size; i++)
            {
                omega = 2 * Math.PI * f;
                Z1 = new Complex(1.0, 0);
                Z2 = new Complex((1.0 - omega * omega * rlcParams.L * rlcParams.C), (omega * rlcParams.R * rlcParams.C));
                Z3 = Z1 / Z2;
                rlcResults.Add(new FilterResults { Frequency = f, AmplSpectrum = Z3.Magnitude, PhaseSpectrum = Z3.Phase });
                f += df;
            }
        }

        private void ColorSelection(object sender, RoutedEventArgs e)
        {
            // Zastąpiono ColorPickerWindow standardowym oknem Windows Forms (dostępnym w projekcie)
            using (System.Windows.Forms.ColorDialog colorDialog = new System.Windows.Forms.ColorDialog())
            {
                if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    // Konwersja System.Drawing.Color (WinForms) na System.Windows.Media.Color (WPF)
                    Color wpfColor = Color.FromArgb(colorDialog.Color.A, colorDialog.Color.R, colorDialog.Color.G, colorDialog.Color.B);
                    Brush brush = new SolidColorBrush(wpfColor);

                    if (sender is System.Windows.Controls.Button btn)
                    {
                        btn.Background = brush;
                    }
                }
            }
        }

        private void resetValue_Click(object sender, RoutedEventArgs e)
        {
            this.txtMagnitude.Text = "10";
        }
        private void btnDraw_Click(object sender, RoutedEventArgs e)
        {
            // Draw Waveforms - oblicza parametry i rysuje wykres
            btnRun_Click(sender, e);
        }

        private void btnRedraw_Click(object sender, RoutedEventArgs e)
        {
            // Redraw Graph - sprawdza czy parametry się zmieniły i przelicza jeśli tak
            // Jeśli nie ma jeszcze danych, przelicza automatycznie
            if (rlcResults == null || rlcResults.Count == 0 || ParametersChanged())
            {
                btnRun_Click(sender, e);
            }
            else
            {
                // Tylko odświeża wykres bez ponownych obliczeń
                chart01.Series.Clear();
                chart01.Legends.Clear();
                chart01.Titles.Clear();

                CheckBox[] chkArray = { this.chkMagnitude, this.chkPhase };
                Button[] btnArray = { this.btnMagnitude, this.btnPhase };
                FilterGrapher grapher = new FilterGrapher();
                grapher.WaveGrapher(chart01, rlcResults, chkArray, btnArray);
            }
        }

        private bool ParametersChanged()
        {
            // Sprawdza czy parametry w polach tekstowych różnią się od zapisanych w rlcParams
            double value;
            int size;

            if (!Double.TryParse(txtMagnitude.Text, out value) || value != rlcParams.Uin) return true;
            if (!Double.TryParse(txtFreqMin.Text, out value) || value != rlcParams.Fmin) return true;
            if (!Double.TryParse(txtFreqMax.Text, out value) || value != rlcParams.Fmax) return true;
            if (!Double.TryParse(txtResistance.Text, out value) || value != rlcParams.R) return true;
            if (!Double.TryParse(txtInductance.Text, out value) || value != rlcParams.L) return true;
            if (!Double.TryParse(txtCapacitance.Text, out value) || value != rlcParams.C) return true;
            if (!Int32.TryParse(txtPoints.Text, out size) || size != rlcParams.Size) return true;

            return false;
        }
        private void filterParams_Click(object sender, RoutedEventArgs e)
        {
            ParamWindow ParamDialog = new ParamWindow();
            ParamDialog.txtPoints.Text = this.txtPoints.Text;
            ParamDialog.txtResistance.Text = this.txtResistance.Text;
            ParamDialog.txtCapacitance.Text = this.txtCapacitance.Text;
            ParamDialog.txtInductance.Text = this.txtInductance.Text;
            ParamDialog.txtMagnitude.Text = this.txtMagnitude.Text;
            ParamDialog.txtFreqMin.Text = this.txtFreqMin.Text;
            ParamDialog.txtFreqMax.Text = this.txtFreqMax.Text;
            bool? dialogResults = ParamDialog.ShowDialog();
        }

        private void aboutWindow_Click(object sender, RoutedEventArgs e)
        {
            About aboutWindow = new About();
            aboutWindow.ShowDialog();
        }
    }

}

