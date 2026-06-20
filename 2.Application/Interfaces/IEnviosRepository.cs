using Examen.Application.Dtos;
using Examen.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Application.Interfaces
{
    public interface IEnviosRepository
    {

        Task<List<EnvioReporteDto>> ObtenerDatosReporteAsync(DateTime fechaInicio, DateTime fechaFin);
        Task<EnvioPdfDto?> ObtenerEnvioPorIdAsync(int idEnvio);

        Task<List<EnvioReporteDto>> ObtenerEnviosPorRangoAsync(DateTime fechaInicio, DateTime fechaFin);

        Task AddAsync(Envio envio);
        Task AddRangeAsync(IEnumerable<Envio> envios);
        Task<Envio?> GetByIdAsync(int id);
        Task<IEnumerable<Envio>> GetAllAsync();
        Task UpdateAsync(Envio envio);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();

        // Consultas para reportes
        Task<IEnumerable<Envio>> GetByDateRangeAsync(DateTime fechaInicio, DateTime fechaFin);
        Task<IEnumerable<Envio>> GetByEstadoAsync(string estado);
        Task<(int totalEnvios, decimal pesoTotal, decimal costoTotal, Dictionary<string, int> enviosPorEstado)>
            GetResumenAsync(DateTime fechaInicio, DateTime fechaFin);

        // Validaciones opcionales
        Task<bool> ExisteCodigoAsync(string codigoEnvio);
    }
}
