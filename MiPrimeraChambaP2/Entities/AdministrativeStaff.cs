using System;

namespace MiPrimeraChambaP2.Entities
{
    public class AdministrativeStaff: Employee
    {
        public string Area { get; set; } = string.Empty;
        public string WorkSchedule { get; set; } = string.Empty;

    }
}
