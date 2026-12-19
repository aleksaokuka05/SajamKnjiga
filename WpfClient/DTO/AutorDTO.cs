using Core.Models;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace SajamKnjiga.DTO
{
    // Izvor: OISISI, Vezbe 5, CRUDExample (DTO)
    public class AutorDTO : INotifyPropertyChanged, IDataErrorInfo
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

        private DateTime? datumRodjenja;
        public DateTime? DatumRodjenja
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

        private string telefon = string.Empty;
        public string Telefon
        {
            get { return telefon; }
            set
            {
                if (value != telefon)
                {
                    telefon = value;
                    OnPropertyChanged("Telefon");
                }
            }
        }

        private string godineIskustva = string.Empty;
        public string GodineIskustva
        {
            get { return godineIskustva; }
            set
            {
                if (value != godineIskustva)
                {
                    godineIskustva = value;
                    OnPropertyChanged("GodineIskustva");
                }
            }
        }

        private string ulica = string.Empty;
        public string Ulica
        {
            get { return ulica; }
            set
            {
                if (value != ulica)
                {
                    ulica = value;
                    OnPropertyChanged("Ulica");
                }
            }
        }

        private string broj = string.Empty;
        public string Broj
        {
            get { return broj; }
            set
            {
                if (value != broj)
                {
                    broj = value;
                    OnPropertyChanged("Broj");
                }
            }
        }

        private string grad = string.Empty;
        public string Grad
        {
            get { return grad; }
            set
            {
                if (value != grad)
                {
                    grad = value;
                    OnPropertyChanged("Grad");
                }
            }
        }

        private string drzava = string.Empty;
        public string Drzava
        {
            get { return drzava; }
            set
            {
                if (value != drzava)
                {
                    drzava = value;
                    OnPropertyChanged("Drzava");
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
            Telefon = autor.Telefon;
            GodineIskustva = autor.GodineIskustva.ToString();
        }


        // Za formu za izmenu, gde treba i adresa
        public AutorDTO(Autor autor, Adresa? adresa) : this(autor)
        {
            if (adresa != null)
            {
                Ulica = adresa.Ulica;
                Broj = adresa.Broj;
                Grad = adresa.Grad;
                Drzava = adresa.Drzava;
            }
        }

        public Autor ToAutor()
        {
            return new Autor
            {
                Id = Id,
                Ime = Ime.Trim(),
                Prezime = Prezime.Trim(),
                DatumRodjenja = DatumRodjenja.GetValueOrDefault(),
                Telefon = Telefon.Trim(),
                Imejl = Imejl.Trim(),
                BrojLicneKarte = BrojLicneKarte.Trim(),
                GodineIskustva = int.Parse(GodineIskustva)
            };
        }

        public Adresa ToAdresa()
        {
            return new Adresa(Ulica.Trim(), Broj.Trim(), Grad.Trim(), Drzava.Trim());
        }

        // Izvor: OISISI, Vezbe 8, ValidationExample (IDataErrorInfo)
        public string Error => string.Empty;

        // Vraca poruku o gresci za polje, a prazan tekst ako je polje ispravno
        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case "Ime": return ProveriTekst(Ime);
                    case "Prezime": return ProveriTekst(Prezime);
                    case "Ulica": return ProveriTekst(Ulica);
                    case "Broj": return ProveriTekst(Broj);
                    case "Grad": return ProveriTekst(Grad);
                    case "Drzava": return ProveriTekst(Drzava);

                    case "DatumRodjenja":
                        if (DatumRodjenja == null) return "Datum je obavezan";
                        if (DatumRodjenja >= DateTime.Today) return "Datum mora biti u prošlosti";
                        return string.Empty;

                    case "Telefon":
                        if (!Regex.IsMatch(Telefon.Trim(), @"^\+?[0-9]{6,15}$")) return "Unesite samo cifre, npr. 0641234567";
                        return string.Empty;

                    case "Imejl":
                        if (!Regex.IsMatch(Imejl.Trim(), @"^[^@\s|]+@[^@\s|]+\.[^@\s|]+$")) return "Primer: ime@gmail.com";
                        return string.Empty;

                    case "BrojLicneKarte":
                        if (!Regex.IsMatch(BrojLicneKarte.Trim(), "^[0-9]{9}$")) return "Broj mora imati 9 cifara";
                        return string.Empty;

                    case "GodineIskustva":
                        if (!int.TryParse(GodineIskustva, out int godine) || godine < 0) return "Unesite ceo broj, 0 ili veći";
                        return string.Empty;
                }

                return string.Empty;
            }
        }

        // Znak | razdvaja polja u fajlu, pa ne sme da bude u tekstu
        private string ProveriTekst(string tekst)
        {
            if (string.IsNullOrWhiteSpace(tekst)) return "Polje je obavezno";
            if (tekst.Contains('|')) return "Znak | nije dozvoljen";
            return string.Empty;
        }

        private readonly string[] _poljaZaProveru =
        {
            "Ime", "Prezime", "DatumRodjenja", "Telefon", "Imejl", "BrojLicneKarte",
            "GodineIskustva", "Ulica", "Broj", "Grad", "Drzava"
        };

        public bool IsValid
        {
            get
            {
                foreach (string polje in _poljaZaProveru)
                {
                    if (this[polje] != string.Empty) return false;
                }

                return true;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
                PropertyChanged(this, new PropertyChangedEventArgs("IsValid"));
            }
        }
    }
}