using Examen.Application.Dtos;
using Examen.Application.Interfaces;
using Examen.Domain.Entities;
using Examen.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Infrastructure.Repositories
{
    public class EnviosRepository:IEnviosRepository
    {
        private readonly AppDbContext _context;

        public EnviosRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EnvioReporteDto>> ObtenerDatosReporteAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            var datos = await _context.Envios
                .Where(e => e.FechaRegistro >= fechaInicio && e.FechaRegistro <= fechaFin)
                .OrderBy(e => e.FechaRegistro)
                .Select(e => new EnvioReporteDto
                {
                    CodigoEnvio = e.CodigoEnvio,
                    Remitente = e.Remitente,
                    Destinatario = e.Destinatario,
                    CiudadOrigen = e.CiudadOrigen,
                    CiudadDestino = e.CiudadDestino,
                    Peso = e.Peso,
                    Estado = e.Estado,
                    Costo = e.Costo,
                    FechaRegistro = e.FechaRegistro
                })
                .ToListAsync();

            return datos;
        }

        public async Task<EnvioPdfDto?> ObtenerEnvioPorIdAsync(int idEnvio)
        {
            var envio = await _context.Envios
                .Where(e => e.IdEnvio == idEnvio)
                .Select(e => new EnvioPdfDto
                {
                    CodigoEnvio = e.CodigoEnvio,
                    Remitente = e.Remitente,
                    Destinatario = e.Destinatario,
                    CiudadOrigen = e.CiudadOrigen,
                    CiudadDestino = e.CiudadDestino,
                    Peso = e.Peso,
                    Estado = e.Estado,
                    Costo = e.Costo,
                    FechaRegistro = e.FechaRegistro
                })
                .FirstOrDefaultAsync();

            return envio;
        }

        public async Task<List<EnvioReporteDto>> ObtenerEnviosPorRangoAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _context.Envios
                .Where(e => e.FechaRegistro >= fechaInicio && e.FechaRegistro <= fechaFin.AddHours(23).AddMinutes(59).AddSeconds(59))
                .Select(e => new EnvioReporteDto
                {
                    CodigoEnvio = e.CodigoEnvio,
                    Remitente = e.Remitente,
                    Destinatario = e.Destinatario,
                    CiudadOrigen = e.CiudadOrigen,
                    CiudadDestino = e.CiudadDestino,
                    Peso = e.Peso,
                    Estado = e.Estado,
                    Costo = e.Costo,
                    FechaRegistro = e.FechaRegistro
                })
                .ToListAsync();
        }




        public async Task AddAsync(Envio envio) => await _context.Envios.AddAsync(envio);

        public async Task AddRangeAsync(IEnumerable<Envio> envios) => await _context.Envios.AddRangeAsync(envios);

        public async Task<Envio?> GetByIdAsync(int id) => await _context.Envios.FindAsync(id);

        public async Task<IEnumerable<Envio>> GetAllAsync() => await _context.Envios.ToListAsync();

        public async Task UpdateAsync(Envio envio)
        {
            _context.Envios.Update(envio);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var envio = await _context.Envios.FindAsync(id);
            if (envio != null)
                _context.Envios.Remove(envio);
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task<IEnumerable<Envio>> GetByDateRangeAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _context.Envios
                .Where(e => e.FechaRegistro >= fechaInicio && e.FechaRegistro <= fechaFin)
                .ToListAsync();
        }

        public async Task<IEnumerable<Envio>> GetByEstadoAsync(string estado)
        {
            return await _context.Envios
                .Where(e => e.Estado == estado)
                .ToListAsync();
        }

        public async Task<(int totalEnvios, decimal pesoTotal, decimal costoTotal, Dictionary<string, int> enviosPorEstado)>
            GetResumenAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            var envios = await GetByDateRangeAsync(fechaInicio, fechaFin);

            int total = envios.Count();
            decimal peso = envios.Sum(e => e.Peso);
            decimal costo = envios.Sum(e => e.Costo);
            var porEstado = envios.GroupBy(e => e.Estado)
                                  .ToDictionary(g => g.Key, g => g.Count());

            return (total, peso, costo, porEstado);
        }

        public async Task<bool> ExisteCodigoAsync(string codigoEnvio)
        {
            return await _context.Envios.AnyAsync(e => e.CodigoEnvio == codigoEnvio);
        }
    }
}
