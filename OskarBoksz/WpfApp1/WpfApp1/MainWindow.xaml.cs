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

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    
    public partial class MainWindow : Window
    {
        Image image01;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void openFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Image Files|*.bmp;*.png;*.jpg|All Files|*.*";
            openDialog.InitialDirectory = @"PictureViewer";
            openDialog.Title = "Load Picture";
            if (openDialog.ShowDialog().Value)
            {
                string fileName = openDialog.FileName;
                image01 = new Image();

                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                bi.UriSource = new Uri(fileName, UriKind.RelativeOrAbsolute);
                bi.EndInit();
                image01.Source = bi;

                Grid.SetColumn(image01, 0);
                Grid.SetRow(image01, 1);
                Grid.SetColumnSpan(image01, 2);
                grid01.Children.Add(image01);
            }
            else
            {
                MessageBox.Show("Nie wybrałeś pliku","Informacja o otwarciu pliku",MessageBoxButton.OK,MessageBoxImage.Warning);
            }
        }

        private void clearImage_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnOpen_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {

        }

        private void exit_Click(object sender, RoutedEventArgs e)
        {

        }

        private void chkBox_Checked(object sender, RoutedEventArgs e)
        {
            if (image01 != null)
            {
                image01.Strech = Stretch.Fill;
                grid01.UpdateLayout();
            }
        }

        private void chkBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (image01 != null)
            {
                image01.Strech = Stretch.Fill;
                grid01.UpdateLayout();
            }
        }
    }
    }
}
