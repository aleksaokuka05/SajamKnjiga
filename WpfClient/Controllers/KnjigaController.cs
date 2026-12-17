using Core.DAO;
using Core.Models;
using Core.Observer;

namespace SajamKnjiga.Controllers
{
    // Izvor: OISISI, Vezbe 7, MVCExample (Controller)
    public class KnjigaController
    {
        private readonly KnjigaDAO _knjigaDAO;

        public KnjigaController(KnjigaDAO knjigaDAO)
        {
            _knjigaDAO = knjigaDAO;
        }

        public List<Knjiga> GetAllKnjige()
        {
            return _knjigaDAO.GetAllKnjige();
        }

        public void Subscribe(IObserver observer)
        {
            _knjigaDAO.KnjigaSubject.Subscribe(observer);
        }
    }
}