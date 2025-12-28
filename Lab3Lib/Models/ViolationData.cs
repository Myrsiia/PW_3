using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3Lib.Models
{
    public class ViolationData
    {
        public string ViolatorName { get; set; }
        public string CarNumber { get; set; }
        public string CarColor { get; set; }
        public string CarBrand { get; set; }
        public string ViolationRule { get; set; }
        public decimal FineAmount { get; set; }
        public DateTime ViolationDate { get; set; }

        public override string ToString()
        {
            return $"[{ViolationDate:dd.MM.yyyy HH:mm}] {CarNumber} ({CarBrand}, {CarColor}) - {ViolationRule}. Штраф: {FineAmount} грн.";
        }
    }
}
