
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace SajamKnjiga.Controllers
{
    // Izvor: OISISI, Vezbe 7, MVCExample (Controller)
    public class PosetilacController
    {
        private readonly PosetilacDAO _posetilacDAO;
        private readonly AdresaDAO _adresaDAO;
        private readonly KupovinaDAO _kupovinaDAO;
        private readonly StavkaListeZeljaDAO _stavkaListeZeljaDAO;

        public PosetilacController(
            PosetilacDAO posetilacDAO,
            AdresaDAO adresaDAO,
            KupovinaDAO kupovinaDAO,
            StavkaListeZeljaDAO stavkaListeZeljaDAO)
        {
            _posetilacDAO = posetilacDAO;
            _adresaDAO = adresaDAO;
            _kupovinaDAO = kupovinaDAO;
            _stavkaListeZeljaDAO = stavkaListeZeljaDAO;
        }

        public List<Posetilac> GetAllPosetioci()
        {
            List<Posetilac> posetioci =
                _posetilacDAO.GetAllPosetioci();

            foreach (Posetilac posetilac in posetioci)
            {
                posetilac.Adresa =
                    _adresaDAO.GetAdresaById(posetilac.AdresaId);
            }

            return posetioci;
        }

        public Posetilac? GetPosetilacById(int id)
        {
            Posetilac? posetilac =
                _posetilacDAO.GetPosetilacById(id);

            if (posetilac is not null)
            {
                posetilac.Adresa =
                    _adresaDAO.GetAdresaById(posetilac.AdresaId);
            }

            return posetilac;
        }

        public Adresa? GetAdresa(int adresaId)
        {
            return _adresaDAO.GetAdresaById(adresaId);
        }

        // Provera da li broj clanske karte vec postoji
        private void ProveriBrojClanskeKarte(Posetilac posetilac)
        {
            foreach (Posetilac postojeci
                in _posetilacDAO.GetAllPosetioci())
            {
                if (postojeci.BrojClanskeKarte ==
                    posetilac.BrojClanskeKarte &&
                    postojeci.Id != posetilac.Id)
                {
                    throw new InvalidOperationException(
                        "Posetilac sa tim brojem clanske karte vec postoji.");
                }
            }
        }

        // Dodavanje posetioca i njegove adrese
        public void Add(Posetilac posetilac, Adresa adresa)
        {
            ProveriBrojClanskeKarte(posetilac);

            _adresaDAO.AddAdresa(adresa);

            posetilac.AdresaId = adresa.Id;
            posetilac.Adresa = adresa;

            _posetilacDAO.AddPosetilac(posetilac);
        }

        // Izmena posetioca
        public void Update(Posetilac posetilac, Adresa adresa)
        {
            Posetilac? postojeci =
                _posetilacDAO.GetPosetilacById(posetilac.Id);

            if (postojeci is null)
            {
                throw new InvalidOperationException(
                    "Posetilac nije pronadjen.");
            }

            ProveriBrojClanskeKarte(posetilac);

            adresa.Id = postojeci.AdresaId;

            if (_adresaDAO.UpdateAdresa(adresa) is null)
            {
                _adresaDAO.AddAdresa(adresa);
            }

            posetilac.AdresaId = adresa.Id;
            posetilac.Adresa = adresa;

            // Cuva postojece kupovine i listu zelja
            posetilac.Kupovine = postojeci.Kupovine;
            posetilac.ListaZelja = postojeci.ListaZelja;

            _posetilacDAO.UpdatePosetilac(posetilac);
        }

        public void Delete(int posetilacId)
        {
            ProveriDaLiSeKoristi(posetilacId);

            // brise se i adresa posetioca, da ne ostane neiskoriscena u adrese.csv
            Posetilac? posetilac = _posetilacDAO.RemovePosetilac(posetilacId);

            if (posetilac != null)
            {
                _adresaDAO.RemoveAdresa(posetilac.AdresaId);
            }
        }

        // Posetilac sa kupovinama ili listom zelja ne sme da se obrise,
        // da ne ostanu podaci koji pokazuju na nepostojeceg posetioca (isto kao u konzoli)
        private void ProveriDaLiSeKoristi(int posetilacId)
        {
            int brojKupovina = 0;

            foreach (Kupovina kupovina in _kupovinaDAO.GetAllKupovine())
            {
                if (kupovina.PosetilacId == posetilacId)
                {
                    brojKupovina++;
                }
            }

            int brojZelja = _stavkaListeZeljaDAO.PronadjiListuZeljaPosetioca(posetilacId).Count;

            if (brojKupovina > 0 || brojZelja > 0)
            {
                throw new InvalidOperationException(
                    $"Posetilac ne može da se obriše jer ima kupovine ({brojKupovina}) ili knjige na listi želja ({brojZelja}).");
            }
        }

        // Prijavljivanje posmatraca
        public void Subscribe(IObserver observer)
        {
            _posetilacDAO.PosetilacSubject.Subscribe(observer);
        }
    }
}
