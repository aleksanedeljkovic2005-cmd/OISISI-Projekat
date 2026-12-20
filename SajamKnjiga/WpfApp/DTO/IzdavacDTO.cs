using Core.Models;

namespace WpfApp.DTO
{
    public class IzdavacDTO
    {
        public int Id { get; }
        public string Sifra { get; }
        public string Naziv { get; }
        public string Sef { get; }
        public int BrojAutora { get; }
        public int BrojKnjiga { get; }

        public IzdavacDTO(Izdavac izdavac, Autor? sef)
        {
            Id = izdavac.Id;
            Sifra = izdavac.Sifra;
            Naziv = izdavac.Naziv;
            Sef = sef != null ? $"{sef.Ime} {sef.Prezime}" : "-";
            BrojAutora = izdavac.AutoriIds.Count;
            BrojKnjiga = izdavac.KnjigeIds.Count;
        }
    }
}