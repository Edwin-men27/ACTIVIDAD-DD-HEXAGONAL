using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Caso_Estudio_Aplicacion.App.Domain.Users
{
    public class Usuario
    {
        public int? Id { get; set; }
        public string Nombre { get; set; }
        public string Clave { get; set; }
        public string Rol { get; set; }
        public string? CreadoEn { get; set; }
        public string? ActualizadoEn { get; set; }
    }

    // Crear Constructor
    
}
