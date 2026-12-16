using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SajamKnjiga
{
   

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Prozor zauzima 3/4 sirine i visine ekrana
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;


        }


        // Dugmad rade nad entitetom ciji je tab trenutno otvoren
        private string? NazivAktivnogTaba()
        {
            return ((TabItem)Tabovi.SelectedItem).Header.ToString();
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Dodavanje - " + NazivAktivnogTaba());
        }

        private void Izmeni_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Izmena - " + NazivAktivnogTaba());
        }

        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Brisanje - " + NazivAktivnogTaba());
        }

        private void Pretrazi_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Pretraga - " + NazivAktivnogTaba() + ": " + PoljePretrage.Text);
        }


    }
}