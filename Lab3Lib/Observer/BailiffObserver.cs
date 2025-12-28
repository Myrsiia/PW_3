using Lab3Lib.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3Lib.Observer
{
    public class BailiffObserver : IViolationObserver
    {
        public string Name { get; private set; }
        public string ObserverType => "Судовий пристав";
        private List<ViolationData> _messageHistory = new List<ViolationData>();

        public BailiffObserver(string name)
        {
            Name = name;
        }

        public void Update(ViolationData violation)
        {
            _messageHistory.Add(violation);
            Console.WriteLine($"\n[{Name}] Повідомлення для судового пристава:");
            Console.WriteLine($"Новий боржник: {violation.ViolatorName}");
            Console.WriteLine($"Сума боргу: {violation.FineAmount} грн.");
            Console.WriteLine($"Термін сплати: {violation.ViolationDate.AddDays(30):dd.MM.yyyy}");
            Console.WriteLine($"Додано до реєстру боржників");
        }

        public List<ViolationData> GetMessageHistory() => _messageHistory.ToList();
        public void ClearHistory() => _messageHistory.Clear();
    }
}
