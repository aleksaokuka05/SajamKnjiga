using System.ComponentModel;
using Core.Models;
using System.Collections.Generic;
using System.Globalization;              
using System.Text.RegularExpressions;

namespace SajamKnjiga.DTO
{
    // Izvor: OISISI, Vezbe 5, CRUDExample (DTO) i Vezbe 8, ValidationExample (IDataErrorInfo)
    public class KnjigaDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }
        
        public List<Autor> Autori { get; set; } = new List<Autor>();
        private string isbn = string.Empty;
        public string ISBN
        {
            get { return isbn; }
            set
            {
                if (value != isbn)
                {
                    isbn = value;
                    OnPropertyChanged("ISBN");
                }
            }
        }

        private string naziv = string.Empty;
        public string Naziv
        {
            get { return naziv; }
            set
            {
                if (value != naziv)
                {
                    naziv = value;
                    OnPropertyChanged("Naziv");
                }
            }
        }

        
        private string cena = string.Empty;
        public string Cena
        {
            get { return cena; }
            set
            {
                if (value != cena)
                {
                    cena = value;
                    OnPropertyChanged("Cena");
                }
            }
        }

        private string godinaIzdanja = string.Empty;
        public string GodinaIzdanja
        {
            get { return godinaIzdanja; }
            set
            {
                if (value != godinaIzdanja)
                {
                    godinaIzdanja = value;
                    OnPropertyChanged("GodinaIzdanja");
                }
            }
        }

        private string zanr = string.Empty;
        public string Zanr
        {
            get { return zanr; }
            set
            {
                if (value != zanr)
                {
                    zanr = value;
                    OnPropertyChanged("Zanr");
                }
            }
        }

        //  javlja promenu, da forma zna kad je polje popunjeno
        private string brojStrana = string.Empty;
        public string BrojStrana
        {
            get { return brojStrana; }
            set
            {
                if (value != brojStrana)
                {
                    brojStrana = value;
                    OnPropertyChanged("BrojStrana");
                }
            }
        }

        // null znaci da izdavac jos nije izabran
        private int? izdavacId;
        public int? IzdavacId
        {
            get { return izdavacId; }
            set
            {
                if (value != izdavacId)
                {
                    izdavacId = value;
                    OnPropertyChanged("IzdavacId");
                }
            }
        }

        public KnjigaDTO()
        {
        }

        public KnjigaDTO(Knjiga knjiga)
        {
            Id = knjiga.Id;
            ISBN = knjiga.ISBN;
            Naziv = knjiga.Naziv;
            Zanr = knjiga.Zanr;
            Cena = knjiga.Cena.ToString("F2", CultureInfo.InvariantCulture);   
            GodinaIzdanja = knjiga.GodinaIzdanja.ToString();                   
            BrojStrana = knjiga.BrojStrana.ToString();                          
            IzdavacId = knjiga.IzdavacId;
            Autori = new List<Autor>(knjiga.Autori);
        }

        // NOVO: od unetih podataka pravi knjigu
        public Knjiga ToKnjiga()
        {
            return new Knjiga
            {
                Id = Id,
                ISBN = ISBN.Trim(),
                Naziv = Naziv.Trim(),
                Zanr = Zanr.Trim(),
                Cena = ProcitajCenu(Cena).GetValueOrDefault(),
                GodinaIzdanja = int.Parse(GodinaIzdanja),
                BrojStrana = int.Parse(BrojStrana),
                IzdavacId = IzdavacId.GetValueOrDefault(),
                Autori = new List<Autor>(Autori)
            };
        }

        // NOVO: validacija, isto kao u AutorDTO
        public string Error => string.Empty;

        // Vraca poruku o gresci za polje, a prazan tekst ako je polje ispravno
        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case "ISBN":
                        if (!Regex.IsMatch(ISBN.Trim(), "^[0-9-]+$")) return "Samo cifre i crtice";
                        int brojCifara = ISBN.Count(char.IsDigit);
                        if (brojCifara != 10 && brojCifara != 13) return "ISBN ima 10 ili 13 cifara";
                        return string.Empty;

                    case "Naziv": return ProveriTekst(Naziv);
                    case "Zanr": return ProveriTekst(Zanr);

                    case "Cena":
                        decimal? iznos = ProcitajCenu(Cena);
                        if (iznos == null || iznos <= 0) return "Unesite cenu veću od 0, npr. 1299.99";
                        return string.Empty;

                    case "GodinaIzdanja":
                        if (!int.TryParse(GodinaIzdanja, out int godina) || godina < 1 || godina > DateTime.Today.Year)
                            return $"Unesite godinu do {DateTime.Today.Year}";
                        return string.Empty;

                    case "BrojStrana":
                        if (!int.TryParse(BrojStrana, out int strane) || strane < 1) return "Unesite ceo broj veći od 0";
                        return string.Empty;

                    case "IzdavacId":
                        if (IzdavacId == null) return "Izaberite izdavača";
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

        // Prihvata i tacku i zarez, npr. 1299.99 ili 1299,99
        private static decimal? ProcitajCenu(string tekst)
        {
            string ocisceno = tekst.Trim().Replace(',', '.');

            if (decimal.TryParse(ocisceno, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal iznos))
            {
                return iznos;
            }

            return null;
        }

        private readonly string[] _poljaZaProveru =
        {
            "ISBN", "Naziv", "Zanr", "Cena", "GodinaIzdanja", "BrojStrana", "IzdavacId"
        };

        // true tek kad su sva polja ispravna, za dugme Potvrdi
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