using System;

namespace MiPrimeraChambaP2.Entities
{
    public class Administrator: Teacher
    {
        public string Position { get; set; } = string.Empty;
        public string AreaResponsability {  get; set; } = string.Empty;

    }
}
