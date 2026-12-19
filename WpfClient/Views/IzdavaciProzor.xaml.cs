using Core.Models;
using Core.Observer;
using SajamKnjiga.Controllers;
using SajamKnjiga.DTO;
using System.Collections.ObjectModel;
using System.Windows;

namespace SajamKnjiga.Views
{
    // Izvor: OISISI, Vezbe 7, MVCExample (Observer i MVC)
    public partial class IzdavaciProzor : Window, IObserver
    {
        private readonly IzdavacController _izdavacController;

        public ObservableCollection<IzdavacDTO> Izdavaci { get; set; }

        public IzdavaciProzor(IzdavacController izdavacController)
        {
            InitializeComponent();

            _izdavacController = izdavacController;
            Izdavaci = new ObservableCollection<IzdavacDTO>();

            DataContext = this;

            _izdavacController.Subscribe(this);
            Update();
        }

        public void Update()
        {
            Izdavaci.Clear();

            foreach (Izdavac izdavac in _izdavacController.GetAllIzdavaci())
            {
                Izdavaci.Add(new IzdavacDTO(izdavac, _izdavacController.GetSefIzdavaca(izdavac)));
            }
        }

        // Posle zatvaranja prozor vise ne prima obavestenja
        protected override void OnClosed(EventArgs e)
        {
            _izdavacController.Unsubscribe(this);
            base.OnClosed(e);
        }

        private void Zatvori_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}