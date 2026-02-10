using System;
using System.Globalization;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace MiPrimeraChambaP2.Entities
{
    public abstract class MiembroComunidad: Persona
    {
        public int Id { get; set; }
        public string Rol {  get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone {  get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;

    }
}
