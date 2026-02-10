using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraChambaP2.Entities
{
    public class Teacher: Employee
    {
         public string Specialization { get; set; } = string.Empty;
         public string AcademicDegree { get; set; } = string.Empty;
    }
}
