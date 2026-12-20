using Core.Models;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace WpfApp.DTO
{
    public class KnjigaDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }

        private string isbn = "";
        public string ISBN { get => isbn; set => Postavi(ref isbn, value); }

        private string naziv = "";
        public string Naziv { get => naziv; set => Postavi(ref naziv, value); }

        private string zanr = "";
        public string Zanr { get => zanr; set => Postavi(ref zanr, value); }

        private string godinaIzdanja = DateTime.Now.Year.ToString();
        public string GodinaIzdanja { get => godinaIzdanja; set => Postavi(ref godinaIzdanja, value); }

        private string cena = "";
        public string Cena { get => cena; set => Postavi(ref cena, value); }

        private string brojStrana = "";
        public string BrojStrana { get => brojStrana; set => Postavi(ref brojStrana, value); }

        private int izdavacId;
        public int IzdavacId { get => izdavacId; set => Postavi(ref izdavacId, value); }

        public List<int> AutoriIds { get; set; } = new List<int>();

        public string IzdavacNaziv { get; set; } = "";
        public string AutoriTekst { get; set; } = "";

        public KnjigaDTO() { }

        public KnjigaDTO(Knjiga k, Izdavac? izdavac, List<Autor> autori)
        {
            Id = k.Id;
            isbn = k.ISBN;
            naziv = k.Naziv;
            zanr = k.Zanr;
            godinaIzdanja = k.GodinaIzdanja.ToString();
            cena = k.Cena.ToString("0.00", CultureInfo.InvariantCulture);
            brojStrana = k.BrojStrana.ToString();
            izdavacId = k.IzdavacId;
            AutoriIds = new List<int>(k.AutoriIds);
            IzdavacNaziv = izdavac != null ? izdavac.Naziv : "";
            AutoriTekst = string.Join(", ", autori.Select(a => a.ToString()));
        }

        public Knjiga ToKnjiga()
        {
            return new Knjiga
            {
                Id = Id,
                ISBN = ISBN.Trim(),
                Naziv = Naziv.Trim(),
                Zanr = Zanr.Trim(),
                GodinaIzdanja = int.Parse(GodinaIzdanja),
                Cena = ParsirajCenu(Cena)!.Value,
                BrojStrana = int.Parse(BrojStrana),
                IzdavacId = IzdavacId,
                AutoriIds = new List<int>(AutoriIds)
            };
        }

        private static decimal? ParsirajCenu(string tekst)
        {
            if (decimal.TryParse(tekst.Trim().Replace(',', '.'), NumberStyles.Number,
                    CultureInfo.InvariantCulture, out decimal c) && c >= 0)
                return c;
            return null;
        }

        public string Error => "";

        public string? this[string polje]
        {
            get
            {
                switch (polje)
                {
                    case nameof(Naziv): return ProveriTekst(Naziv, "Naziv");
                    case nameof(Zanr): return ProveriTekst(Zanr, "Žanr");

                    case nameof(ISBN):
                        if (!Regex.IsMatch(ISBN.Trim(), @"^[0-9-]{10,17}$"))
                            return "ISBN sme da sadrži samo cifre i crtice (10 do 17 znakova).";
                        return null;

                    case nameof(GodinaIzdanja):
                        if (!int.TryParse(GodinaIzdanja, out int g) || g < 1000 || g > DateTime.Now.Year)
                            return $"Unesite godinu od 1000 do {DateTime.Now.Year}.";
                        return null;

                    case nameof(Cena):
                        if (ParsirajCenu(Cena) == null)
                            return "Unesite ispravnu cenu (npr. 1200 ili 999,99).";
                        return null;

                    case nameof(BrojStrana):
                        if (!int.TryParse(BrojStrana, out int s) || s < 1 || s > 10000)
                            return "Unesite broj strana od 1 do 10000.";
                        return null;
                }
                return null;
            }
        }

        private static string? ProveriTekst(string vrednost, string naziv)
        {
            if (string.IsNullOrWhiteSpace(vrednost)) return $"{naziv} je obavezno polje.";
            if (vrednost.Contains('|')) return "Znak | nije dozvoljen.";
            return null;
        }

        private static readonly string[] SvaPolja =
        {
            nameof(ISBN), nameof(Naziv), nameof(Zanr),
            nameof(GodinaIzdanja), nameof(Cena), nameof(BrojStrana)
        };

        public bool IsValid => SvaPolja.All(p => this[p] == null);

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string? name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private void Postavi<T>(ref T polje, T vrednost, [CallerMemberName] string? ime = null)
        {
            if (EqualityComparer<T>.Default.Equals(polje, vrednost))
                return;
            polje = vrednost;
            OnPropertyChanged(ime);
            OnPropertyChanged(nameof(IsValid));
        }
    }
}