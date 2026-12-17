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
using System.Collections.ObjectModel;  
using Core.DAO;                        
using Core.Models;
using Core.Observer;
using SajamKnjiga.Controllers;
using SajamKnjiga.DTO;
using SajamKnjiga.Views;

namespace SajamKnjiga
{

    // Izvor: OISISI, Vezbe 7, MVCExample (Observer i MVC)
    public partial class MainWindow : Window, IObserver
    {
        private DispatcherTimer tajmer;

        private readonly AutorController _autorController;
        public ObservableCollection<AutorDTO> Autori { get; set; }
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
                DatumText.Text = DateTime.Now.ToString("dd.MM.yyyy.");
                VremeText.Text = DateTime.Now.ToString("HH:mm:ss");
            };

            tajmer.Start();


            _autorController = new AutorController(new AutorDAO(), new AdresaDAO());
            Autori = new ObservableCollection<AutorDTO>();
            DataContext = this;

            _autorController.Subscribe(this);
            Update();

        }

       
        public void Update()
        {
            OsveziAutore();
        }

      
        private void OsveziAutore()
        {
            Autori.Clear();

            foreach (Autor autor in _autorController.GetAllAutori())
            {
                Autori.Add(new AutorDTO(autor));
            }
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
            // 1 je tab Autori
            if (Tabovi.SelectedIndex == 1)
            {
                DodajAutora prozor = new DodajAutora(_autorController);
                prozor.Owner = this;
                prozor.ShowDialog();
            }
            else
            {
                MessageBox.Show("Dodavanje - " + NazivAktivnogTaba());
            }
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


        

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Podaci su sačuvani.");
        }

        private void OpenVisitors_Click(object sender, RoutedEventArgs e)
        {
            Tabovi.SelectedIndex = 0;
        }

        private void OpenBooks_Click(object sender, RoutedEventArgs e)
        {
            Tabovi.SelectedIndex = 2;
        }

        private void OpenAuthors_Click(object sender, RoutedEventArgs e)
        {
            Tabovi.SelectedIndex = 1;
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