using Lab3Lib.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3Lib.Observer
{
    public class PoliceObserver : IViolationObserver
    {
        public string Name { get; private set; }
        public string ObserverType => "Дорожня поліція";
        private List<ViolationData> _messageHistory = new List<ViolationData>();

        public PoliceObserver(string name)
        {
            Name = name;
        }

        public void Update(ViolationData violation)
        {
            _messageHistory.Add(violation);
            Console.WriteLine($"\n[{Name}] Повідомлення для поліції:");
            Console.WriteLine($"Нове порушення зареєстровано");
            Console.WriteLine($"Авто: {violation.CarNumber} ({violation.CarBrand})");
            Console.WriteLine($"Порушення: {violation.ViolationRule}");
            Console.WriteLine($"Додано до бази даних порушників");
        }

        public List<ViolationData> GetMessageHistory() => _messageHistory.ToList();
        public void ClearHistory() => _messageHistory.Clear();
    }

}
