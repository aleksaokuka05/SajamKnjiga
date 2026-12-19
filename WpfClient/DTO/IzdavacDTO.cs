using Core.Models;

namespace SajamKnjiga.DTO
{
    // Izvor: OISISI, Vezbe 5, CRUDExample (DTO)
    // Podaci izdavaca za prikaz u tabeli
    public class IzdavacDTO
    {
        public int Id { get; set; }
        public string Sifra { get; set; }
        public string Naziv { get; set; }
        public string SefIzdavaca { get; set; }

        public IzdavacDTO(Izdavac izdavac, Autor? sef)
        {
            Id = izdavac.Id;
            Sifra = izdavac.Sifra;
            Naziv = izdavac.Naziv;
            SefIzdavaca = sef == null ? string.Empty : $"{sef.Ime} {sef.Prezime}";
        }
    }
}