using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Observer
{
    public class Subject
    {
        private readonly List<IObserver> observers = new List<IObserver>();

        public void Subscribe(IObserver observer)
        {
            if (!observers.Contains(observer))
                observers.Add(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            observers.Remove(observer);
        }

        public void NotifyObservers()
        {
            foreach (IObserver observer in observers)
                observer.Update();
        }
    }
}
