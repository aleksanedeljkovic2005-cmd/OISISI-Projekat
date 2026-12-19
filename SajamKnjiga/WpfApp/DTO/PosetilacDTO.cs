using Core.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace WpfApp.DTO
{
    public class PosetilacDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }

        private string ime = "";
        public string Ime { get => ime; set => Postavi(ref ime, value); }

        private string prezime = "";
        public string Prezime { get => prezime; set => Postavi(ref prezime, value); }

        private DateTime? datumRodjenja;
        public DateTime? DatumRodjenja { get => datumRodjenja; set => Postavi(ref datumRodjenja, value); }

        private string telefon = "";
        public string Telefon { get => telefon; set => Postavi(ref telefon, value); }

        private string email = "";
        public string Email { get => email; set => Postavi(ref email, value); }

        private string ulica = "";
        public string Ulica { get => ulica; set => Postavi(ref ulica, value); }

        private string broj = "";
        public string Broj { get => broj; set => Postavi(ref broj, value); }

        private string grad = "";
        public string Grad { get => grad; set => Postavi(ref grad, value); }

        private string drzava = "";
        public string Drzava { get => drzava; set => Postavi(ref drzava, value); }

        private string brojClanskeKarte = "";
        public string BrojClanskeKarte { get => brojClanskeKarte; set => Postavi(ref brojClanskeKarte, value); }

        private string godinaClanstva = DateTime.Now.Year.ToString();
        public string GodinaClanstva { get => godinaClanstva; set => Postavi(ref godinaClanstva, value); }

        private StatusPosetioca status = StatusPosetioca.R;
        public StatusPosetioca Status { get => status; set => Postavi(ref status, value); }

    
        public string AdresaTekst => $"{Ulica} {Broj}, {Grad}, {Drzava}";

        
        public PosetilacDTO() { }

        public PosetilacDTO(Posetilac p, Adresa? a)
        {
            Id = p.Id;
            ime = p.Ime;
            prezime = p.Prezime;
            datumRodjenja = p.DatumRodjenja;
            telefon = p.Telefon;
            email = p.Email;
            brojClanskeKarte = p.BrojClanskeKarte;
            godinaClanstva = p.GodinaClanstva.ToString();
            status = p.Status;
            if (a != null)
            {
                ulica = a.Ulica;
                broj = a.Broj;
                grad = a.Grad;
                drzava = a.Drzava;
            }
        }

        public Posetilac ToPosetilac()
        {
            return new Posetilac(Id, Ime.Trim(), Prezime.Trim(), DatumRodjenja!.Value, 0,
                                 Telefon.Trim(), Email.Trim(), BrojClanskeKarte.Trim(),
                                 int.Parse(GodinaClanstva), Status);
        }

        public Adresa ToAdresa()
        {
            return new Adresa(0, Ulica.Trim(), Broj.Trim(), Grad.Trim(), Drzava.Trim());
        }


        public string Error => "";

        public string? this[string polje]
        {
            get
            {
                switch (polje)
                {
                    case nameof(Ime): return ProveriTekst(Ime, "Ime");
                    case nameof(Prezime): return ProveriTekst(Prezime, "Prezime");
                    case nameof(Ulica): return ProveriTekst(Ulica, "Ulica");
                    case nameof(Broj): return ProveriTekst(Broj, "Broj");
                    case nameof(Grad): return ProveriTekst(Grad, "Grad");
                    case nameof(Drzava): return ProveriTekst(Drzava, "Država");

                    case nameof(DatumRodjenja):
                        if (DatumRodjenja == null) return "Datum rođenja je obavezan.";
                        if (DatumRodjenja > DateTime.Today) return "Datum ne može biti u budućnosti.";
                        return null;

                    case nameof(Telefon):
                        if (!Regex.IsMatch(Telefon.Trim(), @"^\+?[0-9 /-]{6,20}$"))
                            return "Telefon sme da sadrži samo cifre (6 do 20).";
                        return null;

                    case nameof(Email):
                        if (!Regex.IsMatch(Email.Trim(), @"^[^@\s|]+@[^@\s|]+\.[^@\s|]+$"))
                            return "Neispravan email.";
                        return null;

                    case nameof(BrojClanskeKarte):
                        if (!Regex.IsMatch(BrojClanskeKarte.Trim(), @"^SK-\d+-\d{4}$", RegexOptions.IgnoreCase))
                            return "Format: SK-broj-godina (npr. SK-1-2023).";
                        return null;

                    case nameof(GodinaClanstva):
                        if (!int.TryParse(GodinaClanstva, out int g) || g < 1900 || g > DateTime.Now.Year)
                            return $"Unesite godinu od 1900 do {DateTime.Now.Year}.";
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
            nameof(Ime), nameof(Prezime), nameof(DatumRodjenja), nameof(Telefon), nameof(Email),
            nameof(Ulica), nameof(Broj), nameof(Grad), nameof(Drzava),
            nameof(BrojClanskeKarte), nameof(GodinaClanstva)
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
            OnPropertyChanged(nameof(AdresaTekst));
        }
    }
}