using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Application.Dtos
{
    public class ExportRequestDto
    {
        public DateTime FechaInicio { get; set; }   // Fecha inicial del rango
        public DateTime FechaFin { get; set; }      // Fecha final del rango
    }
}
