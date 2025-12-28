using System;
using System.Collections.Generic;
using Lab3Lib.Models;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3Lib.Observer
{
    public interface IViolationObserver
    {
        string Name { get; }
        string ObserverType { get; }
        void Update(ViolationData violation);
        List<ViolationData> GetMessageHistory();
        void ClearHistory();
    }
}
