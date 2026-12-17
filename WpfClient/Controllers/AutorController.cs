using Core.DAO;
using Core.Models;
using Core.Observer;

namespace SajamKnjiga.Controllers
{
    // Izvor: OISISI, Vezbe 7, MVCExample (Controller)
    public class AutorController
    {
        private readonly AutorDAO _autorDAO;
        private readonly AdresaDAO _adresaDAO;

        public AutorController(AutorDAO autorDAO, AdresaDAO adresaDAO)
        {
            _autorDAO = autorDAO;
            _adresaDAO = adresaDAO;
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

        public void Update(Autor autor)
        {
            _autorDAO.UpdateAutor(autor);
        }

        public void Delete(int autorId)
        {
            _autorDAO.RemoveAutor(autorId);
        }

        public void Subscribe(IObserver observer)
        {
            _autorDAO.AutorSubject.Subscribe(observer);
        }
    }
}