
using System;
using System.Windows;
using Core.Models;
using SajamKnjiga.Controllers;
using SajamKnjiga.DTO;

namespace SajamKnjiga.Views
{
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

            Posetilac = posetilac == null
                ? new PosetilacDTO()
                : new PosetilacDTO(
                    _posetilacController.GetPosetilacById(posetilac.Id)!,
                    _posetilacController.GetAdresa(
                        _posetilacController.GetPosetilacById(posetilac.Id)!.AdresaId
                    )
                );

            Statusi = Enum.GetValues(typeof(StatusPosetioca));

            DataContext = this;

            Title = posetilac == null
                ? "Dodavanje posetioca"
                : "Izmena posetioca";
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
