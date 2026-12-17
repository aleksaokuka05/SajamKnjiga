using System.Windows;
using SajamKnjiga.Controllers;
using SajamKnjiga.DTO;

namespace SajamKnjiga.Views
{
    // Izvor: OISISI, Vezbe 8, ValidationExample (AddVehicle)
    public partial class DodajAutora : Window
    {
        private readonly AutorController _autorController;

        public AutorDTO Autor { get; set; }

        public DodajAutora(AutorController autorController)
        {
            InitializeComponent();

            _autorController = autorController;
            Autor = new AutorDTO();
            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _autorController.Add(Autor.ToAutor(), Autor.ToAdresa());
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