using Examen.Application.Interfaces;
using Examen.Domain.Entities;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Application.Services
{
    public class ExportacionBackgroundService : BackgroundService
    {
        private readonly IReporteEnviosService _service;
        private readonly IExportacionesRepository _repository;
        private readonly IRabbitMqConsumer _consumer;

        public ExportacionBackgroundService(IReporteEnviosService service, IExportacionesRepository repository, IRabbitMqConsumer consumer)
        {
            _service = service;
            _repository = repository;
            _consumer = consumer;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var mensaje in _consumer.ConsumeAsync<ExportMessage>("cola-exportaciones", stoppingToken))
            {
                try
                {
                    var datos = await _service.ObtenerDatosReporteAsync(mensaje.FechaInicio, mensaje.FechaFin);
                    var archivo = _service.GenerarExcelEnvios(datos, mensaje.FechaInicio, mensaje.FechaFin);

                    var ruta = Path.Combine("exports", $"{mensaje.IdExportacion}.xlsx");
                    await File.WriteAllBytesAsync(ruta, archivo, stoppingToken);

                    await _repository.ActualizarExportacionAsync(mensaje.IdExportacion, ruta, "Completado");
                }
                catch (Exception ex)
                {
                    await _repository.ActualizarExportacionAsync(mensaje.IdExportacion, null, "Error");
                }
            }
        }
    }

}
