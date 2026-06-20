using Examen.Application.Interfaces;
using Examen.Domain.Entities;
using Examen.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Infrastructure.Repositories
{
    public class ExportacionesRepository : IExportacionesRepository
    {
        private readonly AppDbContext _context;

        public ExportacionesRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task RegistrarExportacionAsync(Exportacion exportacion)
        {
            _context.Exportaciones.Add(exportacion);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarExportacionAsync(Guid id, string? rutaArchivo, string estado)
        {
            var exportacion = await _context.Exportaciones
                .FirstOrDefaultAsync(e => e.IdExportacion == id);

            if (exportacion != null)
            {
                exportacion.Estado = estado;
                exportacion.RutaArchivo = rutaArchivo;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Exportacion?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.Exportaciones.FirstOrDefaultAsync(e => e.IdExportacion == id);
        }
    }
}
