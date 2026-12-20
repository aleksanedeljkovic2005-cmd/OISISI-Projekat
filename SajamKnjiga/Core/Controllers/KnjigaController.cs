using Core.DAO;
using Core.Models;
using Core.Observer;

namespace Core.Controllers
{
    public class KnjigaController
    {
        private readonly KnjigaDAO knjigaDAO = Skladiste.Knjige;
        private readonly AutorDAO autorDAO = Skladiste.Autori;
        private readonly IzdavacDAO izdavacDAO = Skladiste.Izdavaci;
        private readonly KupovinaDAO kupovinaDAO = Skladiste.Kupovine;
        private readonly PosetilacDAO posetilacDAO = Skladiste.Posetioci;

        public List<Knjiga> VratiSve()
        {
            return knjigaDAO.UcitajSve();
        }

        public Knjiga? NadjiPoId(int id)
        {
            return knjigaDAO.NadjiPoId(id);
        }

        public List<Autor> VratiSveAutore()
        {
            return autorDAO.UcitajSve();
        }

        public List<Izdavac> VratiSveIzdavace()
        {
            return izdavacDAO.UcitajSve();
        }

        public Izdavac? NadjiIzdavaca(int izdavacId)
        {
            return izdavacDAO.NadjiPoId(izdavacId);
        }

        public List<Autor> AutoriKnjige(Knjiga knjiga)
        {
            return knjiga.AutoriIds
                .Select(id => autorDAO.NadjiPoId(id))
                .Where(a => a != null)
                .Select(a => a!)
                .ToList();
        }

        public bool PostojiIsbn(string isbn, int osimKnjigeId)
        {
            return knjigaDAO.UcitajSve().Any(k =>
                k.Id != osimKnjigeId &&
                k.ISBN.ToLower() == isbn.ToLower());
        }

        public int BrojKupovinaKnjige(int knjigaId)
        {
            return kupovinaDAO.UcitajSve().Count(k => k.KnjigaId == knjigaId);
        }

        public void Dodaj(Knjiga knjiga)
        {
            knjigaDAO.Dodaj(knjiga);

            foreach (int autorId in knjiga.AutoriIds)
            {
                Autor? autor = autorDAO.NadjiPoId(autorId);
                if (autor != null && !autor.KnjigeIds.Contains(knjiga.Id))
                {
                    autor.KnjigeIds.Add(knjiga.Id);
                    autorDAO.Izmeni(autor);
                }
            }

            Izdavac? izdavac = izdavacDAO.NadjiPoId(knjiga.IzdavacId);
            if (izdavac != null && !izdavac.KnjigeIds.Contains(knjiga.Id))
            {
                izdavac.KnjigeIds.Add(knjiga.Id);
                izdavacDAO.Izmeni(izdavac);
            }
        }

        public void Izmeni(Knjiga izmenjena)
        {
            Knjiga? postojeca = knjigaDAO.NadjiPoId(izmenjena.Id);
            if (postojeca == null)
                return;

            // ako je promenjen izdavac: knjiga se sklanja kod starog i dodaje kod novog
            if (postojeca.IzdavacId != izmenjena.IzdavacId)
            {
                Izdavac? stari = izdavacDAO.NadjiPoId(postojeca.IzdavacId);
                if (stari != null && stari.KnjigeIds.Remove(postojeca.Id))
                    izdavacDAO.Izmeni(stari);

                Izdavac? novi = izdavacDAO.NadjiPoId(izmenjena.IzdavacId);
                if (novi != null && !novi.KnjigeIds.Contains(postojeca.Id))
                {
                    novi.KnjigeIds.Add(postojeca.Id);
                    izdavacDAO.Izmeni(novi);
                }

                postojeca.IzdavacId = izmenjena.IzdavacId;
            }

            postojeca.ISBN = izmenjena.ISBN;
            postojeca.Naziv = izmenjena.Naziv;
            postojeca.Zanr = izmenjena.Zanr;
            postojeca.GodinaIzdanja = izmenjena.GodinaIzdanja;
            postojeca.Cena = izmenjena.Cena;
            postojeca.BrojStrana = izmenjena.BrojStrana;
            knjigaDAO.Izmeni(postojeca);
        }

        public void Obrisi(int id)
        {
            Knjiga? knjiga = knjigaDAO.NadjiPoId(id);
            if (knjiga == null)
                return;

            List<int> obrisaneKupovine = new List<int>();
            foreach (Kupovina k in kupovinaDAO.UcitajSve().Where(k => k.KnjigaId == id))
            {
                obrisaneKupovine.Add(k.Id);
                kupovinaDAO.Obrisi(k.Id);
            }

            foreach (Posetilac p in posetilacDAO.UcitajSve())
            {
                bool promenjen = p.ListaZeljaIds.Remove(id);
                if (p.KupovineIds.RemoveAll(kid => obrisaneKupovine.Contains(kid)) > 0)
                    promenjen = true;
                if (promenjen)
                    posetilacDAO.Izmeni(p);
            }

            foreach (Autor a in autorDAO.UcitajSve())
            {
                if (a.KnjigeIds.Remove(id))
                    autorDAO.Izmeni(a);
            }

            foreach (Izdavac i in izdavacDAO.UcitajSve())
            {
                if (i.KnjigeIds.Remove(id))
                    izdavacDAO.Izmeni(i);
            }

            knjigaDAO.Obrisi(id);
        }

        public void Subscribe(IObserver observer)
        {
            knjigaDAO.Subject.Subscribe(observer);
        }
    }
}