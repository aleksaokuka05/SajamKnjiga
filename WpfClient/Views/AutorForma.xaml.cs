using System.Windows;
using SajamKnjiga.Controllers;
using SajamKnjiga.DTO;

namespace SajamKnjiga.Views
{
    // Izvor: OISISI, Vezbe 8, ValidationExample (AddVehicle)
    
    public partial class AutorForma : Window
    {
        private readonly AutorController _autorController;
        private readonly bool _izmena;

        public AutorDTO Autor { get; set; }

        public AutorForma(AutorController autorController, AutorDTO? autor = null)
        {
            InitializeComponent();

            _autorController = autorController;
            _izmena = autor != null;
            Autor = autor ?? new AutorDTO();
            DataContext = this;

            if (_izmena)
            {
                Title = "Izmena autora";
            }
            else
            {
                TabKnjige.Visibility = Visibility.Collapsed;
            }
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_izmena)
                {

                    _autorController.Update(Autor.ToAutor(), Autor.ToAdresa());
                }
                else
                {
                    _autorController.Add(Autor.ToAutor(), Autor.ToAdresa());
                }
                    Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}