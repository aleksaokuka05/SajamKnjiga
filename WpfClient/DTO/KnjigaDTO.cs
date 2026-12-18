using System.ComponentModel;
using Core.Models;
using System.Collections.Generic;
namespace SajamKnjiga.DTO
{
    // Izvor: OISISI, Vezbe 5, CRUDExample (DTO)
    public class KnjigaDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public int BrojStrana { get; set; }
        public int IzdavacId { get; set; }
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

        private decimal cena;
        public decimal Cena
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

        private int godinaIzdanja;
        public int GodinaIzdanja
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

        public KnjigaDTO()
        {
        }

        public KnjigaDTO(Knjiga knjiga)
        {
            Id = knjiga.Id;
            ISBN = knjiga.ISBN;
            Naziv = knjiga.Naziv;
            Cena = knjiga.Cena;
            GodinaIzdanja = knjiga.GodinaIzdanja;
            Zanr = knjiga.Zanr;
            BrojStrana = knjiga.BrojStrana;
            IzdavacId = knjiga.IzdavacId;

            Autori = new List<Autor>(knjiga.Autori);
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