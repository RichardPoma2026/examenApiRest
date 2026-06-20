using Examen.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Application.Interfaces
{
    public interface IExportacionesRepository
    {
        Task RegistrarExportacionAsync(Exportacion exportacion);
        Task ActualizarExportacionAsync(Guid id, string? rutaArchivo, string estado);
        Task<Exportacion?> ObtenerPorIdAsync(Guid id);
    }
}
