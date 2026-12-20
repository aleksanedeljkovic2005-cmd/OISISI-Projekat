using Core.DAO;
using Core.Models;
using Core.Observer;

namespace Core.Controllers
{
    public class IzdavacController
    {
        private readonly IzdavacDAO izdavacDAO = Skladiste.Izdavaci;
        private readonly AutorDAO autorDAO = Skladiste.Autori;

        public List<Izdavac> VratiSve()
        {
            return izdavacDAO.UcitajSve();
        }

        public Autor? NadjiSefa(int sefId)
        {
            return autorDAO.NadjiPoId(sefId);
        }

        public void Subscribe(IObserver observer)
        {
            izdavacDAO.Subject.Subscribe(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            izdavacDAO.Subject.Unsubscribe(observer);
        }
    }
}