using Core.DAO;
using Core.Models;
using Core.Observer;

namespace Core.Controllers
{
    public class PosetilacController
    {
        private readonly PosetilacDAO posetilacDAO = Skladiste.Posetioci;
        private readonly AdresaDAO adresaDAO = Skladiste.Adrese;
        private readonly KupovinaDAO kupovinaDAO = Skladiste.Kupovine;
        private readonly KnjigaDAO knjigaDAO = Skladiste.Knjige;
        private readonly AutorDAO autorDAO = Skladiste.Autori;

        public List<Posetilac> VratiSve()
        {
            return posetilacDAO.UcitajSve();
        }

        public Posetilac? NadjiPoId(int id)
        {
            return posetilacDAO.NadjiPoId(id);
        }

        public Adresa? NadjiAdresu(int adresaId)
        {
            return adresaDAO.NadjiPoId(adresaId);
        }

        // da li neki drugi posetilac vec ima ovaj broj clanske karte
        public bool PostojiBrojKarte(string brojKarte, int osimPosetiocaId)
        {
            return posetilacDAO.UcitajSve().Any(p =>
                p.Id != osimPosetiocaId &&
                p.BrojClanskeKarte.ToLower() == brojKarte.ToLower());
        }

        public void Dodaj(Posetilac posetilac, Adresa adresa)
        {
            adresaDAO.Dodaj(adresa);
            posetilac.AdresaId = adresa.Id;
            posetilacDAO.Dodaj(posetilac);
        }

        public void Izmeni(Posetilac izmenjen, Adresa novaAdresa)
        {
            Posetilac? postojeci = posetilacDAO.NadjiPoId(izmenjen.Id);
            if (postojeci == null)
                return;

            // menjaju se samo osnovni podaci; liste kupovina i zelja ostaju iste
            postojeci.Ime = izmenjen.Ime;
            postojeci.Prezime = izmenjen.Prezime;
            postojeci.DatumRodjenja = izmenjen.DatumRodjenja;
            postojeci.Telefon = izmenjen.Telefon;
            postojeci.Email = izmenjen.Email;
            postojeci.BrojClanskeKarte = izmenjen.BrojClanskeKarte;
            postojeci.GodinaClanstva = izmenjen.GodinaClanstva;
            postojeci.Status = izmenjen.Status;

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

            posetilacDAO.Izmeni(postojeci);
        }

        public void Obrisi(int id)
        {
            Posetilac? posetilac = posetilacDAO.NadjiPoId(id);
            if (posetilac == null)
                return;

            // 1. brisu se sve njegove kupovine
            foreach (Kupovina k in kupovinaDAO.UcitajSve().Where(k => k.PosetilacId == id))
                kupovinaDAO.Obrisi(k.Id);

            // 2. sklanja se iz lista kupaca i lista zelja svih knjiga
            foreach (Knjiga knjiga in knjigaDAO.UcitajSve())
            {
                bool promenjena = knjiga.KupciIds.Remove(id) | knjiga.ListaZeljaIds.Remove(id);
                if (promenjena)
                    knjigaDAO.Izmeni(knjiga);
            }

            // 3. brise se posetilac
            int adresaId = posetilac.AdresaId;
            posetilacDAO.Obrisi(id);

            // 4. adresa se brise samo ako je vise niko ne koristi (ni posetilac ni autor)
            bool adresaSeKoristi = posetilacDAO.UcitajSve().Any(p => p.AdresaId == adresaId)
                                || autorDAO.UcitajSve().Any(a => a.AdresaId == adresaId);
            if (!adresaSeKoristi)
                adresaDAO.Obrisi(adresaId);
        }

        public void Subscribe(IObserver observer)
        {
            posetilacDAO.Subject.Subscribe(observer);
        }
    }
}