using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraChambaP2.Entities
{
    public class Professor: Teacher
    {
        public string AssignedClassroom {  get; set; } = string.Empty;
        public int NumberOfSubjects { get; set; }
    }
}
