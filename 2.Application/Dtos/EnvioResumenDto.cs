using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Application.Dtos
{
    public class EnvioResumenDto
    {
        public int TotalEnvios { get; set; }
        public decimal PesoTotal { get; set; }
        public decimal CostoTotal { get; set; }
        public Dictionary<string, int> EnviosPorEstado { get; set; } = new();
    }
}
