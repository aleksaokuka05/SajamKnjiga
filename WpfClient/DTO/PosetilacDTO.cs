
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using Core.Models;

namespace SajamKnjiga.DTO
{
    // Izvor: OISISI, Vezbe 5, CRUDExample (DTO) i Vezbe 8, ValidationExample (IDataErrorInfo)
    public class PosetilacDTO : INotifyPropertyChanged, IDataErrorInfo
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

        private string kontaktTelefon = string.Empty;
        public string KontaktTelefon
        {
            get { return kontaktTelefon; }
            set
            {
                if (value != kontaktTelefon)
                {
                    kontaktTelefon = value;
                    OnPropertyChanged("KontaktTelefon");
                }
            }
        }

        private string email = string.Empty;
        public string Email
        {
            get { return email; }
            set
            {
                if (value != email)
                {
                    email = value;
                    OnPropertyChanged("Email");
                }
            }
        }

        private string brojClanskeKarte = string.Empty;
        public string BrojClanskeKarte
        {
            get { return brojClanskeKarte; }
            set
            {
                if (value != brojClanskeKarte)
                {
                    brojClanskeKarte = value;
                    OnPropertyChanged("BrojClanskeKarte");
                }
            }
        }

        private string trenutnaGodinaClanstva = string.Empty;
        public string TrenutnaGodinaClanstva
        {
            get { return trenutnaGodinaClanstva; }
            set
            {
                if (value != trenutnaGodinaClanstva)
                {
                    trenutnaGodinaClanstva = value;
                    OnPropertyChanged("TrenutnaGodinaClanstva");
                }
            }
        }

        private StatusPosetioca status = StatusPosetioca.Regular;
        public StatusPosetioca Status
        {
            get { return status; }
            set
            {
                if (value != status)
                {
                    status = value;
                    OnPropertyChanged("Status");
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

        public string Adresa => string.IsNullOrEmpty(Ulica) ? string.Empty : $"{Ulica} {Broj}, {Grad}, {Drzava}";

        public PosetilacDTO()
        {
        }

        public PosetilacDTO(Posetilac posetilac)
        {
            Id = posetilac.Id;
            Ime = posetilac.Ime;
            Prezime = posetilac.Prezime;
            DatumRodjenja = posetilac.DatumRodjenja;
            KontaktTelefon = posetilac.KontaktTelefon;
            Email = posetilac.Email;
            BrojClanskeKarte = posetilac.BrojClanskeKarte;
            TrenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva.ToString();
            Status = posetilac.Status;
        }

        public PosetilacDTO(Posetilac posetilac, Adresa? adresa)
            : this(posetilac)
        {
            if (adresa != null)
            {
                Ulica = adresa.Ulica;
                Broj = adresa.Broj;
                Grad = adresa.Grad;
                Drzava = adresa.Drzava;
            }
        }

        public Posetilac ToPosetilac()
        {
            return new Posetilac
            {
                Id = Id,
                Ime = Ime.Trim(),
                Prezime = Prezime.Trim(),
                DatumRodjenja = DatumRodjenja.GetValueOrDefault(),
                KontaktTelefon = KontaktTelefon.Trim(),
                Email = Email.Trim(),
                BrojClanskeKarte = BrojClanskeKarte.Trim(),
                TrenutnaGodinaClanstva = int.Parse(TrenutnaGodinaClanstva),
                Status = Status
            };
        }

        public Adresa ToAdresa()
        {
            return new Adresa(
                Ulica.Trim(),
                Broj.Trim(),
                Grad.Trim(),
                Drzava.Trim()
            );
        }

        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case "Ime":
                        return ProveriTekst(Ime);

                    case "Prezime":
                        return ProveriTekst(Prezime);

                    case "Ulica":
                        return ProveriTekst(Ulica);

                    case "Broj":
                        return ProveriTekst(Broj);

                    case "Grad":
                        return ProveriTekst(Grad);

                    case "Drzava":
                        return ProveriTekst(Drzava);

                    case "DatumRodjenja":
                        if (DatumRodjenja == null)
                            return "Datum je obavezan";

                        if (DatumRodjenja >= DateTime.Today)
                            return "Datum mora biti u prošlosti";

                        return string.Empty;

                    case "KontaktTelefon":
                        if (!Regex.IsMatch(
                            KontaktTelefon.Trim(),
                            @"^\+?[0-9]{6,15}$"))
                            return "Unesite ispravan broj telefona";

                        return string.Empty;

                    case "Email":
                        if (!Regex.IsMatch(
                            Email.Trim(),
                            @"^[^@\s|]+@[^@\s|]+\.[^@\s|]+$"))
                            return "Unesite ispravnu email adresu";

                        return string.Empty;

                    case "BrojClanskeKarte":
                        return ProveriTekst(BrojClanskeKarte);

                    case "TrenutnaGodinaClanstva":
                        if (!int.TryParse(TrenutnaGodinaClanstva, out int godina)
                            || godina < 1)
                            return "Unesite ispravnu godinu";

                        if (godina > DateTime.Today.Year)
                            return "Godina ne može biti u budućnosti";

                        return string.Empty;
                }

                return string.Empty;
            }
        }

        private string ProveriTekst(string tekst)
        {
            if (string.IsNullOrWhiteSpace(tekst))
                return "Polje je obavezno";

            if (tekst.Contains('|'))
                return "Znak | nije dozvoljen";

            return string.Empty;
        }

        private readonly string[] _poljaZaProveru =
        {
            "Ime",
            "Prezime",
            "DatumRodjenja",
            "KontaktTelefon",
            "Email",
            "BrojClanskeKarte",
            "TrenutnaGodinaClanstva",
            "Ulica",
            "Broj",
            "Grad",
            "Drzava"
        };

        public bool IsValid
        {
            get
            {
                foreach (string polje in _poljaZaProveru)
                {
                    if (this[polje] != string.Empty)
                        return false;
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

