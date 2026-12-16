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
    }
}