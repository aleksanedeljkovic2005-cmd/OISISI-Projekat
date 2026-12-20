using Core.DAO;
using Core.Models;
using Core.Observer;

namespace Core.Controllers
{
    public class AutorController
    {
        private readonly AutorDAO autorDAO = Skladiste.Autori;
        private readonly AdresaDAO adresaDAO = Skladiste.Adrese;
        private readonly KnjigaDAO knjigaDAO = Skladiste.Knjige;
        private readonly IzdavacDAO izdavacDAO = Skladiste.Izdavaci;
        private readonly PosetilacDAO posetilacDAO = Skladiste.Posetioci;

        public List<Autor> VratiSve()
        {
            return autorDAO.UcitajSve();
        }

        public Autor? NadjiPoId(int id)
        {
            return autorDAO.NadjiPoId(id);
        }

        public Adresa? NadjiAdresu(int adresaId)
        {
            return adresaDAO.NadjiPoId(adresaId);
        }

        public bool PostojiBrojLicneKarte(string brojLicneKarte, int osimAutoraId)
        {
            return autorDAO.UcitajSve().Any(a =>
                a.Id != osimAutoraId &&
                a.BrojLicneKarte == brojLicneKarte);
        }

        public void Dodaj(Autor autor, Adresa adresa)
        {
            adresaDAO.Dodaj(adresa);
            autor.AdresaId = adresa.Id;
            autorDAO.Dodaj(autor);
        }

        public void Izmeni(Autor izmenjen, Adresa novaAdresa)
        {
            Autor? postojeci = autorDAO.NadjiPoId(izmenjen.Id);
            if (postojeci == null)
                return;

            postojeci.Ime = izmenjen.Ime;
            postojeci.Prezime = izmenjen.Prezime;
            postojeci.DatumRodjenja = izmenjen.DatumRodjenja;
            postojeci.Telefon = izmenjen.Telefon;
            postojeci.Email = izmenjen.Email;
            postojeci.BrojLicneKarte = izmenjen.BrojLicneKarte;
            postojeci.GodineIskustva = izmenjen.GodineIskustva;

            Adresa? staraAdresa = adresaDAO.NadjiPoId(postojeci.AdresaId);
            if (staraAdresa == null)
            {
                adresaDAO.Dodaj(novaAdresa);
                postojeci.AdresaId = novaAdresa.Id;
            }
            else
            {
                novaAdresa.Id = staraAdresa.Id;
                adresaDAO.Izmeni(novaAdresa);
            }

            autorDAO.Izmeni(postojeci);
        }

        public Izdavac? IzdavacKomeJeSef(int autorId)
        {
            return izdavacDAO.UcitajSve().FirstOrDefault(i => i.SefId == autorId);
        }

        public int BrojKnjigaAutora(int autorId)
        {
            return knjigaDAO.UcitajSve().Count(k => k.AutoriIds.Contains(autorId));
        }

        public bool Obrisi(int id)
        {
            Autor? autor = autorDAO.NadjiPoId(id);
            if (autor == null)
                return false;

            if (IzdavacKomeJeSef(id) != null)
                return false;

            foreach (Knjiga knjiga in knjigaDAO.UcitajSve())
            {
                if (knjiga.AutoriIds.Remove(id))
                    knjigaDAO.Izmeni(knjiga);
            }

            foreach (Izdavac izdavac in izdavacDAO.UcitajSve())
            {
                if (izdavac.AutoriIds.Remove(id))
                    izdavacDAO.Izmeni(izdavac);
            }

            int adresaId = autor.AdresaId;
            autorDAO.Obrisi(id);

            bool adresaSeKoristi = autorDAO.UcitajSve().Any(a => a.AdresaId == adresaId)
                                || posetilacDAO.UcitajSve().Any(p => p.AdresaId == adresaId);
            if (!adresaSeKoristi)
                adresaDAO.Obrisi(adresaId);

            return true;
        }

        public void Subscribe(IObserver observer)
        {
            autorDAO.Subject.Subscribe(observer);
        }
    }
}