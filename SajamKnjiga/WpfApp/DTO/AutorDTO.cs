using Core.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace WpfApp.DTO
{
    public class AutorDTO : INotifyPropertyChanged, IDataErrorInfo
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

        private string brojLicneKarte = "";
        public string BrojLicneKarte { get => brojLicneKarte; set => Postavi(ref brojLicneKarte, value); }

        private string godineIskustva = "0";
        public string GodineIskustva { get => godineIskustva; set => Postavi(ref godineIskustva, value); }

        public string AdresaTekst => $"{Ulica} {Broj}, {Grad}, {Drzava}";

        public AutorDTO() { }

        public AutorDTO(Autor a, Adresa? adresa)
        {
            Id = a.Id;
            ime = a.Ime;
            prezime = a.Prezime;
            datumRodjenja = a.DatumRodjenja.ToDateTime(TimeOnly.MinValue);
            telefon = a.Telefon;
            email = a.Email;
            brojLicneKarte = a.BrojLicneKarte;
            godineIskustva = a.GodineIskustva.ToString();
            if (adresa != null)
            {
                ulica = adresa.Ulica;
                broj = adresa.Broj;
                grad = adresa.Grad;
                drzava = adresa.Drzava;
            }
        }

        public Autor ToAutor()
        {
            return new Autor
            {
                Id = Id,
                Ime = Ime.Trim(),
                Prezime = Prezime.Trim(),
                DatumRodjenja = DateOnly.FromDateTime(DatumRodjenja!.Value),
                Telefon = Telefon.Trim(),
                Email = Email.Trim(),
                BrojLicneKarte = BrojLicneKarte.Trim(),
                GodineIskustva = int.Parse(GodineIskustva)
            };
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

                    case nameof(BrojLicneKarte):
                        if (!Regex.IsMatch(BrojLicneKarte.Trim(), @"^\d{9}$"))
                            return "Broj lične karte ima tačno 9 cifara.";
                        return null;

                    case nameof(GodineIskustva):
                        if (!int.TryParse(GodineIskustva, out int g) || g < 0 || g > 100)
                            return "Unesite broj od 0 do 100.";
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
            nameof(BrojLicneKarte), nameof(GodineIskustva)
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