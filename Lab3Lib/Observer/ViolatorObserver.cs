using Lab3Lib.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3Lib.Observer
{
    public class ViolatorObserver : IViolationObserver
    {
        public string Name { get; private set; }
        public string ObserverType => "Порушник";
        private List<ViolationData> _messageHistory = new List<ViolationData>();

        public ViolatorObserver(string name)
        {
            Name = name;
        }

        public void Update(ViolationData violation)
        {
            _messageHistory.Add(violation);
            Console.WriteLine($"\n[{Name}] Повідомлення для порушника:");
            Console.WriteLine($"Ви порушили правило: {violation.ViolationRule}");
            Console.WriteLine($"Штраф: {violation.FineAmount} грн.");
            Console.WriteLine($"Термін сплати: {violation.ViolationDate.AddDays(10):dd.MM.yyyy}");
        }

        public List<ViolationData> GetMessageHistory() => _messageHistory.ToList();
        public void ClearHistory() => _messageHistory.Clear();
    }

}
