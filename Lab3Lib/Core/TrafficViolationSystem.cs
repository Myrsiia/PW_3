using Lab3Lib.Models;
using Lab3Lib.Observer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab3Lib.Core
{
    public class TrafficViolationSystem : IViolationObservable
    {
        private static readonly Lazy<TrafficViolationSystem> _instance =
            new Lazy<TrafficViolationSystem>(() => new TrafficViolationSystem());

        public static TrafficViolationSystem Instance => _instance.Value;

        private List<IViolationObserver> _observers = new List<IViolationObserver>();
        private List<ViolationData> _allViolations = new List<ViolationData>();

        private TrafficViolationSystem() { }

        public TrafficViolationSystem(bool forTest)
        {
            _observers = new List<IViolationObserver>();
            _allViolations = new List<ViolationData>();
        }

        public void Subscribe(IViolationObserver observer)
        {
            if (observer == null)
                throw new ArgumentNullException(nameof(observer));

            if (!_observers.Any(o => o.Name == observer.Name && o.ObserverType == observer.ObserverType))
            {
                _observers.Add(observer);
                Console.WriteLine($"{observer.ObserverType} '{observer.Name}' підписався на систему");
            }
        }

        public void Unsubscribe(IViolationObserver observer)
        {
            if (observer == null)
                throw new ArgumentNullException(nameof(observer));

            var existing = _observers.FirstOrDefault(o => o.Name == observer.Name && o.ObserverType == observer.ObserverType);
            if (existing != null)
            {
                _observers.Remove(existing);
                Console.WriteLine($"{observer.ObserverType} '{observer.Name}' відписався від системи");
            }
        }

        public void NotifyObservers(ViolationData violation)
        {
            if (violation == null)
                throw new ArgumentNullException(nameof(violation));

            foreach (var observer in _observers)
            {
                observer.Update(violation);
            }
        }

        public void RegisterViolation(ViolationData violation)
        {
            if (violation == null)
                throw new ArgumentNullException(nameof(violation));

            _allViolations.Add(violation);
            Console.WriteLine($"\n=== НОВЕ ПОРУШЕННЯ ЗАРЕЄСТРОВАНО ===");
            Console.WriteLine(violation.ToString());
            Console.WriteLine("=====================================\n");

            NotifyObservers(violation);
        }

        public List<IViolationObserver> GetSubscribers() => _observers.ToList();
        public List<ViolationData> GetAllViolations() => _allViolations.ToList();
    }
}
