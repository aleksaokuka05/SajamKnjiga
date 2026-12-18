
using System;
using System.Windows;
using Core.Models;
using SajamKnjiga.Controllers;
using SajamKnjiga.DTO;

namespace SajamKnjiga.Views
{
    // Izvor: OISISI, Vezbe 8, ValidationExample (AddVehicle)
    public partial class PosetilacForma : Window
    {
        private readonly PosetilacController _posetilacController;
        private readonly bool _izmena;

        public PosetilacDTO Posetilac { get; set; }

        public Array Statusi { get; set; }


        public PosetilacForma(PosetilacController posetilacController)
            : this(posetilacController, null)
        {
        }

        public PosetilacForma(
            PosetilacController posetilacController,
            PosetilacDTO? posetilac)
        {
            InitializeComponent();

            _posetilacController = posetilacController;
            _izmena = posetilac != null;

           
            Posetilac = new PosetilacDTO();

            if (posetilac != null)
            {
                Posetilac? postojeci = _posetilacController.GetPosetilacById(posetilac.Id);

                if (postojeci != null)
                {
                    Posetilac = new PosetilacDTO(postojeci, _posetilacController.GetAdresa(postojeci.AdresaId));
                }
            }

            Statusi = Enum.GetValues(typeof(StatusPosetioca));

            DataContext = this;

            if (_izmena)
            {
                Title = "Izmena posetioca";
            }
            else
            {
                //  tabovi Kupljene i Zelje postoje samo kod izmene (8.11)
                Title = "Dodavanje posetioca";
                TabKupljene.Visibility = Visibility.Collapsed;
                TabZelje.Visibility = Visibility.Collapsed;
            }
        }



        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!Posetilac.IsValid)
                    return;

                if (_izmena)
                {
                    _posetilacController.Update(
                        Posetilac.ToPosetilac(),
                        Posetilac.ToAdresa()
                    );
                }
                else
                {
                    _posetilacController.Add(
                        Posetilac.ToPosetilac(),
                        Posetilac.ToAdresa()
                    );
                }

                DialogResult = true;
                Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Greška",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
            }
        }


        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
