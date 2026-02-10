using System;

namespace MiPrimeraChambaP2.Entities
{
    public abstract class Persona
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public int IdCard { get; set; }
        public string Adress  { get; set; } = string.Empty;


    }
}
