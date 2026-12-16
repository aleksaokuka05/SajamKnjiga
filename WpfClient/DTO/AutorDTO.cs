using System.ComponentModel;
using Core.Models;

namespace SajamKnjiga.DTO
{
    // Izvor: OISISI, Vezbe 5, CRUDExample (DTO)
    public class AutorDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string ime = string.Empty;
        public string Ime
        {
            get { return ime; }
            set
            {
                if (value != ime)
                {
                    ime = value;
                    OnPropertyChanged("Ime");
                }
            }
        }

        private string prezime = string.Empty;
        public string Prezime
        {
            get { return prezime; }
            set
            {
                if (value != prezime)
                {
                    prezime = value;
                    OnPropertyChanged("Prezime");
                }
            }
        }

        private string brojLicneKarte = string.Empty;
        public string BrojLicneKarte
        {
            get { return brojLicneKarte; }
            set
            {
                if (value != brojLicneKarte)
                {
                    brojLicneKarte = value;
                    OnPropertyChanged("BrojLicneKarte");
                }
            }
        }

        private DateTime datumRodjenja;
        public DateTime DatumRodjenja
        {
            get { return datumRodjenja; }
            set
            {
                if (value != datumRodjenja)
                {
                    datumRodjenja = value;
                    OnPropertyChanged("DatumRodjenja");
                }
            }
        }

        private string imejl = string.Empty;
        public string Imejl
        {
            get { return imejl; }
            set
            {
                if (value != imejl)
                {
                    imejl = value;
                    OnPropertyChanged("Imejl");
                }
            }
        }

        public AutorDTO()
        {
        }

        public AutorDTO(Autor autor)
        {
            Id = autor.Id;
            Ime = autor.Ime;
            Prezime = autor.Prezime;
            BrojLicneKarte = autor.BrojLicneKarte;
            DatumRodjenja = autor.DatumRodjenja;
            Imejl = autor.Imejl;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}