using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Application.Dtos
{
    public class EnvioReporteDto
    {
        public string CodigoEnvio { get; set; } = string.Empty;
        public string Remitente { get; set; } = string.Empty;
        public string Destinatario { get; set; } = string.Empty;
        public string CiudadOrigen { get; set; } = string.Empty;
        public string CiudadDestino { get; set; } = string.Empty;
        public decimal Peso { get; set; }
        public string Estado { get; set; } = string.Empty;
        public decimal Costo { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
