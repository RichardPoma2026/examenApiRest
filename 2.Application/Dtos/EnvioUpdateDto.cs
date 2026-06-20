using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Application.Dtos
{
    public class EnvioUpdateDto
    {
        public string Remitente { get; set; } = null!;
        public string Destinatario { get; set; } = null!;
        public string CiudadOrigen { get; set; } = null!;
        public string CiudadDestino { get; set; } = null!;
        public decimal Peso { get; set; }
        public string Estado { get; set; } = null!;
        public decimal Costo { get; set; }
    }
}
