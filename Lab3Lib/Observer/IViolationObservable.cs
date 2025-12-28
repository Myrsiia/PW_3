using System;
using System.Collections.Generic;
using Lab3Lib.Models;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3Lib.Observer
{
    public interface IViolationObservable
    {
        void Subscribe(IViolationObserver observer);
        void Unsubscribe(IViolationObserver observer);
        void NotifyObservers(ViolationData violation);
        void RegisterViolation(ViolationData violation);
        List<IViolationObserver> GetSubscribers();
        List<ViolationData> GetAllViolations();
    }

}
