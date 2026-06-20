using ClosedXML.Excel;
using Examen.Application.Dtos;
using Examen.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Application.Services
{
    public class ReporteEnviosService : IReporteEnviosService
    {
        private readonly IEnviosRepository _envioRepository;

        public ReporteEnviosService(IEnviosRepository envioRepository)
        {
            _envioRepository = envioRepository;
        }

        public async Task<List<EnvioReporteDto>> ObtenerDatosReporteAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _envioRepository.ObtenerEnviosPorRangoAsync(fechaInicio, fechaFin);
        }

        public byte[] GenerarExcelEnvios(List<EnvioReporteDto> datos, DateTime fechaInicio, DateTime fechaFin)
        {
            // Aquí usas ClosedXML para generar el Excel
            using var workbook = new XLWorkbook();
            var hoja = workbook.Worksheets.Add("Envios");
            hoja.Cell(1, 1).InsertTable(datos);
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }

}
