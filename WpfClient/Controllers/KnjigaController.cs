
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace SajamKnjiga.Controllers
{

    // Izvor: OISISI, Vezbe 7, MVCExample (Controller)
    public class KnjigaController
    {
        private readonly KnjigaDAO _knjigaDAO;
        private readonly AutorDAO _autorDAO;
        private readonly IzdavacDAO _izdavacDAO;
        private readonly KnjigaAutorDAO _knjigaAutorDAO;
        private readonly KupovinaDAO _kupovinaDAO;                   
        private readonly StavkaListeZeljaDAO _stavkaListeZeljaDAO;   

        public KnjigaController(
            KnjigaDAO knjigaDAO,
            AutorDAO autorDAO,
            IzdavacDAO izdavacDAO,
            KnjigaAutorDAO knjigaAutorDAO,
            KupovinaDAO kupovinaDAO,
            StavkaListeZeljaDAO stavkaListeZeljaDAO)
        {
            _knjigaDAO = knjigaDAO;
            _autorDAO = autorDAO;
            _izdavacDAO = izdavacDAO;
            _knjigaAutorDAO = knjigaAutorDAO;
            _kupovinaDAO = kupovinaDAO;                   
            _stavkaListeZeljaDAO = stavkaListeZeljaDAO;    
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


        // Autori knjige iz knjige_autori.csv, za popunjavanje forme za izmenu
        public List<Autor> GetAutoriKnjige(int knjigaId)
        {
            List<Autor> autori = new List<Autor>();

            foreach (KnjigaAutor veza in _knjigaAutorDAO.PronadjiAutoreKnjige(knjigaId))
            {
                Autor? autor = _autorDAO.GetAutorById(veza.AutorId);

                if (autor != null)
                {
                    autori.Add(autor);
                }
            }

            return autori;
        }

        public void Add(Knjiga knjiga)
        {
            ProveriIsbn(knjiga);

            List<Autor> autori = knjiga.Autori;
            _knjigaDAO.AddKnjiga(knjiga);

            // Knjiga dobija ID tek u AddKnjiga, pa se veze sa autorima cuvaju posle
            SacuvajAutore(knjiga.Id, autori);
        }

        public void Update(Knjiga knjiga)
        {
            Knjiga? postojeca = _knjigaDAO.GetKnjigaById(knjiga.Id);

            if (postojeca is null)
            {
                throw new InvalidOperationException("Knjiga nije pronađena.");
            }

            ProveriIsbn(knjiga);

            // Forma ne zna za kupce i liste zelja, pa se zadrzavaju postojeci
            knjiga.Kupci = postojeca.Kupci;
            knjiga.ListaZeljaPosetilaca = postojeca.ListaZeljaPosetilaca;

            SacuvajAutore(knjiga.Id, knjiga.Autori);
            _knjigaDAO.UpdateKnjiga(knjiga);
        }

        public void Delete(int id)
        {
            ProveriDaLiSeKoristi(id);               
            SacuvajAutore(id, new List<Autor>());   // brisu se i veze sa autorima
            _knjigaDAO.RemoveKnjiga(id);
        }

        // knjiga koja je kupljena ili je na nekoj listi zelja ne sme da se obrise
        private void ProveriDaLiSeKoristi(int knjigaId)
        {
            int brojKupovina = 0;

            foreach (Kupovina kupovina in _kupovinaDAO.GetAllKupovine())
            {
                if (kupovina.KnjigaId == knjigaId)
                {
                    brojKupovina++;
                }
            }

            int brojZelja = _stavkaListeZeljaDAO.PronadjiPosetioceZaKnjigu(knjigaId).Count;

            if (brojKupovina > 0 || brojZelja > 0)
            {
                throw new InvalidOperationException(
                    $"Knjiga ne može da se obriše jer ima kupovine ({brojKupovina}) ili je na listi želja ({brojZelja}).");
            }
        }

        public void Subscribe(IObserver observer)
        {
            _knjigaDAO.KnjigaSubject.Subscribe(observer);
        }


        // Dve knjige ne smeju da imaju isti ISBN
        private void ProveriIsbn(Knjiga knjiga)
        {
            foreach (Knjiga postojeca in _knjigaDAO.GetAllKnjige())
            {
                if (postojeca.ISBN == knjiga.ISBN && postojeca.Id != knjiga.Id)
                {
                    throw new InvalidOperationException("Knjiga sa tim ISBN-om već postoji.");
                }
            }
        }

        // U knjige_autori.csv ostaju tacno izabrani autori knjige
        private void SacuvajAutore(int knjigaId, List<Autor> autori)
        {
            // Brisu se veze sa autorima koji vise nisu izabrani
            foreach (KnjigaAutor veza in _knjigaAutorDAO.PronadjiAutoreKnjige(knjigaId))
            {
                if (!autori.Exists(autor => autor.Id == veza.AutorId))
                {
                    _knjigaAutorDAO.ObrisiKnjigaAutor(knjigaId, veza.AutorId);
                }
            }

            // Dodaju se veze sa novim autorima
            foreach (Autor autor in autori)
            {
                if (_knjigaAutorDAO.PronadjiKnjigaAutor(knjigaId, autor.Id) == null)
                {
                    _knjigaAutorDAO.DodajKnjigaAutor(new KnjigaAutor(knjigaId, autor.Id));
                }
            }
        }
    }
}
