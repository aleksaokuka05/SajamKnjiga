using Core.DAO;
using Core.Models;
using Core.Observer;

namespace SajamKnjiga.Controllers
{
    // Izvor: OISISI, Vezbe 7, MVCExample (Controller)
    // Kontroler za prozor Izdavaci (8.6, File -> Open -> Izdavaci)
    public class IzdavacController
    {
        private readonly IzdavacDAO _izdavacDAO;
        private readonly AutorDAO _autorDAO;

        public IzdavacController(IzdavacDAO izdavacDAO, AutorDAO autorDAO)
        {
            _izdavacDAO = izdavacDAO;
            _autorDAO = autorDAO;
        }

        public List<Izdavac> GetAllIzdavaci()
        {
            return _izdavacDAO.GetAllIzdavaci();
        }

        // Sef izdavaca je autor, cuva se samo njegov ID
        public Autor? GetSefIzdavaca(Izdavac izdavac)
        {
            return _autorDAO.GetAutorById(izdavac.SefIzdavacaId);
        }

        public void Subscribe(IObserver observer)
        {
            _izdavacDAO.IzdavacSubject.Subscribe(observer);
            _autorDAO.AutorSubject.Subscribe(observer);   // promena imena autora menja i kolonu Sef
        }

        public void Unsubscribe(IObserver observer)
        {
            _izdavacDAO.IzdavacSubject.Unsubscribe(observer);
            _autorDAO.AutorSubject.Unsubscribe(observer);
        }
    }
}