using System;

namespace MiPrimeraChambaP2.Entities
{
    public class Employee: MiembroComunidad
    {
        public decimal Salary { get; set; }
        public string Department { get; set; } = string.Empty;
    }
}
