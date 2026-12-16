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
using System.Windows.Threading;

namespace SajamKnjiga
{
   

    public partial class MainWindow : Window
    {
        private DispatcherTimer tajmer;
        public MainWindow()
        {
            InitializeComponent();

            // Prozor zauzima 3/4 sirine i visine ekrana
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            DatumText.Text = DateTime.Now.ToString("dd.MM.yyyy.");
            VremeText.Text = DateTime.Now.ToString("HH:mm:ss");

            tajmer = new DispatcherTimer();
            tajmer.Interval = TimeSpan.FromSeconds(1);

            tajmer.Tick += (s, e) =>
            {
                VremeText.Text = DateTime.Now.ToString("HH:mm:ss");
            };

            tajmer.Start();

        }

        private void Tabovi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source == Tabovi)
            {
                AktivniTabText.Text = NazivAktivnogTaba();
            }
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


        private void New_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("New");
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Save");
        }

        private void OpenVisitors_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Open Visitors");
        }

        private void OpenBooks_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Open Books");
        }

        private void OpenAuthors_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Open Authors");
        }

        private void OpenPublishers_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Open Publishers");
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Sajam knjiga\nAplikacija za upravljanje sajmom knjiga.",
                "About",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }


    }
}