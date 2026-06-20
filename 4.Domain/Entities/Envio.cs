using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Domain.Entities
{
    public class Envio
    {
        public int IdEnvio { get; set; }                // PK
        public string CodigoEnvio { get; set; } = null!; // único, requerido
        public string Remitente { get; set; } = null!;
        public string Destinatario { get; set; } = null!;
        public string CiudadOrigen { get; set; } = null!;
        public string CiudadDestino { get; set; } = null!;
        public decimal Peso { get; set; }               // decimal(8,2)
        public string Estado { get; set; } = "Registrado"; // valores: Registrado, EnTransito, Entregado, Devuelto
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public decimal Costo { get; set; }              // decimal(10,2)
    }
}
