using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Domain.Entities
{
    public class Exportacion
    {
        public Guid IdExportacion { get; set; }          // Identificador único
        public DateTime FechaSolicitud { get; set; }     // Cuándo se pidió la exportación
        public string Estado { get; set; } = "Pendiente"; // Pendiente, Completado, Error
        public string? RutaArchivo { get; set; }         // Ruta del archivo generado
        public string TipoExportacion { get; set; } = string.Empty;
    }
}
