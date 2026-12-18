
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

        public PosetilacDTO Posetilac { get; set; }

        public Array Statusi { get; set; }

        public PosetilacForma(PosetilacController posetilacController)
        {
            InitializeComponent();

            _posetilacController = posetilacController;

            Posetilac = new PosetilacDTO();
            Statusi = Enum.GetValues(typeof(StatusPosetioca));

            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!Posetilac.IsValid)
                    return;

                _posetilacController.Add(
                    Posetilac.ToPosetilac(),
                    Posetilac.ToAdresa()
                );

                DialogResult = true;
                Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
