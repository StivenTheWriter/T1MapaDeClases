using System;

namespace MiPrimeraChambaP2.Entities
{
   
    public class Student: MiembroComunidad
    {
        public string Major {  get; set; } = string.Empty;
        public string Semester {  get; set; } = string.Empty;

    }
}
