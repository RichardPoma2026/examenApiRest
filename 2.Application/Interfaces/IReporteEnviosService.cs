using Examen.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Application.Interfaces
{
    public interface IReporteEnviosService
    {
        Task<List<EnvioReporteDto>> ObtenerDatosReporteAsync(DateTime fechaInicio, DateTime fechaFin);
        byte[] GenerarExcelEnvios(List<EnvioReporteDto> datos, DateTime fechaInicio, DateTime fechaFin);
    }
}
