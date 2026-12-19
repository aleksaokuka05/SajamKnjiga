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
        public AutorDTO? SelectedAutor { get; set; }
        private readonly PosetilacController _posetilacController;
        public ObservableCollection<PosetilacDTO> Posetioci { get; set; }
        public PosetilacDTO? SelectedPosetilac { get; set; }
        public KnjigaDTO? SelectedKnjiga { get; set; }

        private readonly KnjigaController _knjigaController;
        private readonly IzdavacController _izdavacController;  
        public ObservableCollection<KnjigaDTO> Knjige { get; set; }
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


            // Svaki DAO se pravi samo jednom i deli izmedju kontrolera,
            // da svi rade sa istim podacima i istim brojacima ID-jeva
            AdresaDAO adresaDAO = new AdresaDAO();
            AutorDAO autorDAO = new AutorDAO();
            IzdavacDAO izdavacDAO = new IzdavacDAO();
            KnjigaDAO knjigaDAO = new KnjigaDAO();
            PosetilacDAO posetilacDAO = new PosetilacDAO();
            KnjigaAutorDAO knjigaAutorDAO = new KnjigaAutorDAO();

            KupovinaDAO kupovinaDAO = new KupovinaDAO();
            StavkaListeZeljaDAO stavkaListeZeljaDAO = new StavkaListeZeljaDAO();

            _autorController = new AutorController(autorDAO, adresaDAO, izdavacDAO, knjigaAutorDAO);
            Autori = new ObservableCollection<AutorDTO>();

            _posetilacController = new PosetilacController(posetilacDAO, adresaDAO, kupovinaDAO, stavkaListeZeljaDAO);
            Posetioci = new ObservableCollection<PosetilacDTO>();

            _knjigaController = new KnjigaController(knjigaDAO, autorDAO, izdavacDAO, knjigaAutorDAO, kupovinaDAO, stavkaListeZeljaDAO);
            Knjige = new ObservableCollection<KnjigaDTO>();

            _izdavacController = new IzdavacController(izdavacDAO, autorDAO);  

            DataContext = this;

            _autorController.Subscribe(this);
            _posetilacController.Subscribe(this);
            _knjigaController.Subscribe(this);
            Update();

        }

       
        public void Update()
        {
            OsveziPosetioce();
            OsveziAutore();
            OsveziKnjige();
        }

      
        private void OsveziAutore()
        {
            Autori.Clear();

            foreach (Autor autor in _autorController.GetAllAutori())
            {
                Autori.Add(new AutorDTO(autor));
            }
        }

        private void OsveziPosetioce()
        {
            Posetioci.Clear();

            foreach (Posetilac posetilac in _posetilacController.GetAllPosetioci())
            {
                Posetioci.Add(new PosetilacDTO(
                    posetilac,
                    _posetilacController.GetAdresa(posetilac.AdresaId)
                ));
            }
        }

        private void OsveziKnjige()
        {
            Knjige.Clear();

            foreach (Knjiga knjiga in _knjigaController.GetAllKnjige())
            {
                Knjige.Add(new KnjigaDTO(knjiga));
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
            // 0 je tab Posetioci
            if (Tabovi.SelectedIndex == 0)
            {
                PosetilacForma prozor = new PosetilacForma(_posetilacController);
                prozor.Owner = this;
                prozor.ShowDialog();
            }
            // 1 je tab Autori
            else if (Tabovi.SelectedIndex == 1)
            {
                AutorForma prozor = new AutorForma(_autorController);
                prozor.Owner = this;
                prozor.ShowDialog();
            }
            else if (Tabovi.SelectedIndex == 2)
            {
                KnjigaForma prozor = new KnjigaForma(_knjigaController);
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
 
            // 0 je tab Posetioci
            if (Tabovi.SelectedIndex == 0)
            {
                if (SelectedPosetilac  == null)
                {
                    MessageBox.Show("Izaberite posetioca kojeg želite da izmenite.");
                    return;
                }

                PosetilacForma prozor = new PosetilacForma(
                    _posetilacController,
                    SelectedPosetilac
                );

                prozor.Owner = this;
                prozor.ShowDialog();
            }
            // 1 je tab Autori
            else if (Tabovi.SelectedIndex == 1)
            {
                IzmeniAutora();
            }
            else if (Tabovi.SelectedIndex == 2)
            {
                IzmeniKnjigu();
            }
            else
            {
                MessageBox.Show("Izmena - " + NazivAktivnogTaba());
            }
        }

       

        private void IzmeniAutora()
        {
            if (SelectedAutor == null)
            {
                MessageBox.Show("Prvo označite autora u tabeli.");
                return;
            }

            Autor? autor = _autorController.GetAutorById(SelectedAutor.Id);
            if (autor == null) return;

            // Kopija podataka, da Odustani ne promeni tabelu
            AutorDTO kopija = new AutorDTO(autor, _autorController.GetAdresa(autor.AdresaId));

            AutorForma prozor = new AutorForma(_autorController, kopija);
            prozor.Owner = this;
            prozor.ShowDialog();
        }

        private void IzmeniKnjigu()
        {
            if (SelectedKnjiga == null)
            {
                MessageBox.Show("Prvo označite knjigu u tabeli.");
                return;
            }

            Knjiga? knjiga = _knjigaController.GetKnjigaById(SelectedKnjiga.Id);

            if (knjiga == null)
                return;

            KnjigaDTO kopija = new KnjigaDTO(knjiga);

            KnjigaForma prozor = new KnjigaForma(_knjigaController, kopija);
            prozor.Owner = this;
            prozor.ShowDialog();
        }

        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
            // Brisanje posetioca
            if (Tabovi.SelectedIndex == 0)
            {
                if (SelectedPosetilac == null)
                {
                    MessageBox.Show("Izaberite posetioca kojeg želite da obrišete.");
                    return;
                }

                MessageBoxResult rezultat = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete izabranog posetioca?",
                    "Potvrda brisanja",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (rezultat == MessageBoxResult.Yes)
                {
                    try
                    {
                        _posetilacController.Delete(SelectedPosetilac.Id);
                    }
                    catch (InvalidOperationException ex)
                    {
                        MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
            // NOVO: brisanje autora i knjige (8.12)
            else if (Tabovi.SelectedIndex == 1)
            {
                ObrisiAutora();
            }
            else if (Tabovi.SelectedIndex == 2)
            {
                ObrisiKnjigu();
            }
        }

        // NOVO: brisanje autora uz potvrdu (8.12)
        private void ObrisiAutora()
        {
            if (SelectedAutor == null)
            {
                MessageBox.Show("Prvo označite autora u tabeli.");
                return;
            }

            MessageBoxResult rezultat = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete autora {SelectedAutor.Ime} {SelectedAutor.Prezime}?",
                "Potvrda brisanja",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (rezultat != MessageBoxResult.Yes)
                return;

            try
            {
                _autorController.Delete(SelectedAutor.Id);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // NOVO: brisanje knjige uz potvrdu (8.12)
        private void ObrisiKnjigu()
        {
            if (SelectedKnjiga == null)
            {
                MessageBox.Show("Prvo označite knjigu u tabeli.");
                return;
            }

            MessageBoxResult rezultat = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete knjigu {SelectedKnjiga.Naziv}?",
                "Potvrda brisanja",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (rezultat != MessageBoxResult.Yes)
                return;

            try
            {
                _knjigaController.Delete(SelectedKnjiga.Id);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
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
            
            IzdavaciProzor prozor = new IzdavaciProzor(_izdavacController);
            prozor.Owner = this;
            prozor.ShowDialog();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // verzija, opis aplikacije i biografije autora (8.6, Help -> About)
        private void About_Click(object sender, RoutedEventArgs e)
        {
            string tekst =
                "Sajam knjiga, verzija 2.0\n\n" +
                "Desktop aplikacija za evidenciju posetilaca, autora, knjiga i izdavača " +
                "na sajmu knjiga. Omogućava prikaz, dodavanje, izmenu i brisanje podataka, " +
                "koji se čuvaju u CSV datotekama.\n\n" +
                "Autori:\n\n" +
                "Aleksa Okuka (RA205-2024): student treće godine Fakulteta tehničkih nauka " +
                "u Novom Sadu. Na projektu radio posetioce, kupovine, izdavače, meni i statusnu traku.\n\n" +
                "Luka Marceta (RA199-2024): student treće godine Fakulteta tehničkih nauka " +
                "u Novom Sadu. Na projektu radio autore, knjige, adrese, glavni prozor i toolbar.";

            MessageBox.Show(this, tekst, "About", MessageBoxButton.OK, MessageBoxImage.Information);
        }


    }
}