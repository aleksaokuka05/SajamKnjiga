
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace SajamKnjiga.Controllers
{
    

    public class KnjigaController
    {
        private readonly KnjigaDAO _knjigaDAO;
        private readonly AutorDAO _autorDAO;
        private readonly IzdavacDAO _izdavacDAO;

        public KnjigaController(
            KnjigaDAO knjigaDAO,
            AutorDAO autorDAO,
            IzdavacDAO izdavacDAO)
        {
            _knjigaDAO = knjigaDAO;
            _autorDAO = autorDAO;
            _izdavacDAO = izdavacDAO;
        }

        public List<Knjiga> GetAllKnjige()
        {
            return _knjigaDAO.GetAllKnjige();
        }

        public List<Autor> GetAllAutori()
        {
            return _autorDAO.GetAllAutori();
        }

        public List<Izdavac> GetAllIzdavaci()
        {
            return _izdavacDAO.GetAllIzdavaci();
        }

        public Knjiga? GetKnjigaById(int id)
        {
            return _knjigaDAO.GetKnjigaById(id);
        }

        public void Add(Knjiga knjiga)
        {
            _knjigaDAO.AddKnjiga(knjiga);
        }

        public void Update(Knjiga knjiga)
        {
            _knjigaDAO.UpdateKnjiga(knjiga);
        }

        public void Delete(int id)
        {
            _knjigaDAO.RemoveKnjiga(id);
        }

        public void Subscribe(IObserver observer)
        {
            _knjigaDAO.KnjigaSubject.Subscribe(observer);
        }
    }
}
