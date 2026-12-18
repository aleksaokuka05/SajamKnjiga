using Core.DAO;
using Core.Models;
using Core.Observer;
using Core.Services;


namespace SajamKnjiga.Controllers
{
    // Izvor: OISISI, Vezbe 7, MVCExample (Controller)
    public class AutorController
    {
        private readonly AutorDAO _autorDAO;
        private readonly AdresaDAO _adresaDAO;
        private readonly IzdavacDAO _izdavacDAO;
        private readonly KnjigaAutorDAO _knjigaAutorDAO;

        public AutorController(AutorDAO autorDAO, AdresaDAO adresaDAO, IzdavacDAO izdavacDAO, KnjigaAutorDAO knjigaAutorDAO)
        {
            _autorDAO = autorDAO;
            _adresaDAO = adresaDAO;
            _izdavacDAO = izdavacDAO;
            _knjigaAutorDAO = knjigaAutorDAO;
        }

        public List<Autor> GetAllAutori()
        {
            return _autorDAO.GetAllAutori();
        }

        // Adresa se cuva zajedno sa autorom
        public void Add(Autor autor, Adresa adresa)
        {
            ProveriBrojLicneKarte(autor);

            _adresaDAO.AddAdresa(adresa);
            autor.AdresaId = adresa.Id;
            autor.Adresa = adresa;

            _autorDAO.AddAutor(autor);
        }

        // Dva autora ne smeju da imaju isti broj licne karte
        private void ProveriBrojLicneKarte(Autor autor)
        {
            foreach (Autor postojeci in _autorDAO.GetAllAutori())
            {
                if (postojeci.BrojLicneKarte == autor.BrojLicneKarte && postojeci.Id != autor.Id)
                {
                    throw new InvalidOperationException("Autor sa tim brojem lične karte već postoji.");
                }
            }
        }

        public Autor? GetAutorById(int id)
        {
            return _autorDAO.GetAutorById(id);
        }

        public Adresa? GetAdresa(int adresaId)
        {
            return _adresaDAO.GetAdresaById(adresaId);
        }

        public void Update(Autor autor, Adresa adresa)
        {
            Autor? postojeci = _autorDAO.GetAutorById(autor.Id);

            if (postojeci is null)
            {
                throw new InvalidOperationException("Autor nije pronađen.");
            }

            // Ova dva reda proveravaju pravila pre cuvanja
            ProveriBrojLicneKarte(autor);
            ProveriIskustvoSefa(autor);

            // Menja se postojeca adresa, a ako je nema, dodaje se nova
            adresa.Id = postojeci.AdresaId;

            if (_adresaDAO.UpdateAdresa(adresa) is null)
            {
                _adresaDAO.AddAdresa(adresa);
            }

            autor.AdresaId = adresa.Id;
            autor.Adresa = adresa;
            autor.Knjige = postojeci.Knjige;

            _autorDAO.UpdateAutor(autor);
        }

        // Autor koji je sef izdavaca mora da ima dovoljno godina iskustva
        private void ProveriIskustvoSefa(Autor autor)
        {
            foreach (Izdavac izdavac in _izdavacDAO.GetAllIzdavaci())
            {
                if (izdavac.SefIzdavacaId == autor.Id &&
                    autor.GodineIskustva < PublisherService.MinimalnoIskustvoSefa)
                {
                    throw new InvalidOperationException(
                        $"Autor je šef izdavača {izdavac.Naziv} i mora imati najmanje {PublisherService.MinimalnoIskustvoSefa} godina iskustva.");
                }
            }
        }

        // brisanje autora (8.12)
        // Sef izdavaca ne sme da se obrise, jer bi izdavac ostao bez sefa.
        // Brisu se i veze autora sa knjigama i njegova adresa.
        public void Delete(int autorId)
        {
            foreach (Izdavac izdavac in _izdavacDAO.GetAllIzdavaci())
            {
                if (izdavac.SefIzdavacaId == autorId)
                {
                    throw new InvalidOperationException(
                        $"Autor ne može da se obriše jer je šef izdavača {izdavac.Naziv}.");
                }
            }

            foreach (KnjigaAutor veza in _knjigaAutorDAO.PronadjiKnjigeAutora(autorId))
            {
                _knjigaAutorDAO.ObrisiKnjigaAutor(veza.KnjigaId, autorId);
            }

            Autor? autor = _autorDAO.RemoveAutor(autorId);

            if (autor != null)
            {
                _adresaDAO.RemoveAdresa(autor.AdresaId);
            }
        }

        public void Subscribe(IObserver observer)
        {
            _autorDAO.AutorSubject.Subscribe(observer);
        }
    }
}