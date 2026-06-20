using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Domain.Entities
{
    public class ExportMessage
    {
        public Guid IdExportacion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }
}
