using AutoMapper;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
using Examen.Application.Dtos;
using Examen.Application.Interfaces;
using Examen.Domain.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Examen.Application.Services
{
    public class EnviosService
    {
        private readonly IEnviosRepository _enviosRepository;
        private readonly IExportacionesRepository _exportacionesRepository;
        private readonly IMapper _mapper;
        private readonly IRabbitMqPublisher _rabbitMqPublisher;
        private readonly Microsoft.Extensions.Logging.ILogger<EnviosService> _logger;

        public EnviosService(IEnviosRepository enviosRepository, IExportacionesRepository exportacionesRepository, IMapper mapper, IRabbitMqPublisher rabbitMqPublisher, ILogger<EnviosService> logger)
        {
            _enviosRepository = enviosRepository;
            _exportacionesRepository = exportacionesRepository;
            _mapper = mapper;
            _rabbitMqPublisher = rabbitMqPublisher;
            _logger = logger;
        }
        public async Task<(int procesados, int errores, List<string> detalleErrores)> ProcesarCsvAsync(StreamReader reader)
        {
            var lista = new List<Envio>();
            var errores = new List<string>();

            // Saltar cabecera
            await reader.ReadLineAsync();

            string? linea;
            while ((linea = await reader.ReadLineAsync()) is not null)
            {
                var campos = linea.Split(',');

                try
                {
                    var envio = new Envio
                    {
                        CodigoEnvio = campos[0].Trim(),
                        Remitente = campos[1].Trim(),
                        Destinatario = campos[2].Trim(),
                        CiudadOrigen = campos[3].Trim(),
                        CiudadDestino = campos[4].Trim(),
                        Peso = decimal.Parse(campos[5].Trim()),
                        Estado = campos[6].Trim(),
                        Costo = decimal.Parse(campos[7].Trim()),
                        FechaRegistro = DateTime.Now
                    };

                    lista.Add(envio);
                }
                catch (Exception ex)
                {
                    var mensaje = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | Linea: {linea} | Error: {ex.Message}";
                    errores.Add(mensaje);
                }
            }

            await _enviosRepository.AddRangeAsync(lista);
            await _enviosRepository.SaveChangesAsync();

            // Guardar los registros fallidos en un archivo separado (solo los registros que no se poblaron)
            if (errores.Count > 0)
            {
                try
                {
                    var logsDir = Path.Combine(Directory.GetCurrentDirectory(), "logs");
                    if (!Directory.Exists(logsDir)) Directory.CreateDirectory(logsDir);
                    var filePath = Path.Combine(logsDir, "csv_failed.txt");
                    await File.AppendAllLinesAsync(filePath, errores);
                }
                catch
                {
                    // para no detner el flujo
                }
            }

            return (lista.Count, errores.Count, errores);
        }

        public byte[] GenerarExcelEnvios(List<EnvioReporteDto> datos, DateTime fechaInicio, DateTime fechaFin)
        {
            using var workbook = new XLWorkbook();

            // Hoja Resumen
            var ws = workbook.Worksheets.Add("RESUMEN");
            ws.Range("A1:E1").Merge();
            ws.Range("A1:E1").Value = "Resumen de Envíos";
            ws.Range("A1:E1").Style.Font.Bold = true;
            ws.Range("A1:E1").Style.Font.FontSize = 16;
            ws.Range("A1:E1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range("A1:E1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            // Fondo plomo oscuro y texto blanco
            ws.Range("A1:E1").Style.Fill.BackgroundColor = XLColor.FromHtml("#333333");
            ws.Range("A1:E1").Style.Font.FontColor = XLColor.White;


            ws.Cell(2, 1).Value = "Periodo:";
            ws.Cell(2, 1).Style.Font.Bold = true;
            ws.Cell(2, 2).Value = $" {fechaInicio:dd/MM/yyyy} - {fechaFin:dd/MM/yyyy}";
            ws.Cell(3, 1).Value = "Fecha Generación:";
            ws.Cell(3, 1).Style.Font.Bold = true;
            ws.Cell(3, 2).Value = $"{DateTime.Now:dd/MM/yyyy HH:mm}";

            int rowAct = 5;
            ws.Cell(rowAct, 1).Value = "Total Envíos";
            ws.Cell(rowAct, 1).Style.Font.Bold = true;
            ws.Cell(rowAct, 2).Value = datos.Count;

            rowAct++;
            ws.Cell(rowAct, 1).Value = "Peso Total";
            ws.Cell(rowAct, 1).Style.Font.Bold = true;
            ws.Cell(rowAct, 2).Value = datos.Sum(e => e.Peso);

            rowAct++;
            ws.Cell(rowAct, 1).Value = "Costo Total";
            ws.Cell(rowAct, 1).Style.Font.Bold = true;
            ws.Cell(rowAct, 2).Value = datos.Sum(e => e.Costo);
            ws.Cell(rowAct, 2).Style.NumberFormat.Format = "$#,##0.00";

            rowAct++;
            ws.Cell(rowAct, 1).Value = "Envíos por Estado";
            ws.Cell(rowAct, 1).Style.Font.Bold = true;
            ws.Cell(rowAct, 1).Style.Font.FontColor = XLColor.BallBlue;
            foreach (var g in datos.GroupBy(e => e.Estado))
            {
                rowAct++;
                ws.Cell(rowAct, 1).Value = g.Key;
                ws.Cell(rowAct, 1).Style.Font.Bold = true;
                ws.Cell(rowAct, 2).Value = g.Count();
            }
            ws.Columns().AdjustToContents();
            // Hoja Detalle
            var detalle = workbook.Worksheets.Add("Detalle");
            var header = new[] { "Código", "Remitente", "Destinatario", "Origen", "Destino", "Peso", "Estado", "Costo", "Fecha Registro" };

            for (int i = 0; i < header.Length; i++)
            {
                detalle.Cell(1, i + 1).Value = header[i];
                detalle.Cell(1, i + 1).Style.Font.Bold = true;
            }



            for (int row = 0; row < datos.Count; row++)
            {
                var e = datos[row];
                detalle.Cell(row + 2, 1).Value = e.CodigoEnvio;
                detalle.Cell(row + 2, 2).Value = e.Remitente;
                detalle.Cell(row + 2, 3).Value = e.Destinatario;
                detalle.Cell(row + 2, 4).Value = e.CiudadOrigen;
                detalle.Cell(row + 2, 5).Value = e.CiudadDestino;
                detalle.Cell(row + 2, 6).Value = e.Peso;
                detalle.Cell(row + 2, 7).Value = e.Estado;
                detalle.Cell(row + 2, 8).Value = e.Costo;
                detalle.Cell(row + 2, 8).Style.NumberFormat.Format = "$#,##0.00";
                detalle.Cell(row + 2, 9).Value = e.FechaRegistro;
                detalle.Cell(row + 2, 9).Style.DateFormat.Format = "dd/MM/yyyy";
            }

            detalle.Range(1, 1, datos.Count + 1, header.Length).SetAutoFilter();
            detalle.Columns().AdjustToContents();
            detalle.Range(1, 1, 1, header.Length).Style.Fill.BackgroundColor = XLColor.FromHtml("#333333");
            detalle.Range(1, 1, 1, header.Length).Style.Font.FontColor = XLColor.White;
            detalle.SheetView.FreezeRows(1);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public async Task<byte[]?> GenerarPdfEnvioAsync(int idEnvio)
        {
            var dto = await _enviosRepository.ObtenerEnvioPorIdAsync(idEnvio);
            if (dto is null) return null;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.Letter);
                    page.Margin(2, Unit.Centimetre);

                    // ─── Header ───────────────────────────────
                    page.Header().Column(column =>
                    {
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Sistema de Logística").Bold().FontSize(22).FontColor(Colors.Blue.Accent1);
                                col.Item().Text("Detalle de Envío").FontSize(14).FontColor(Color.FromHex("#333333"));
                            });
                            row.RelativeItem().AlignRight().Column(col =>
                            {
                                col.Item().Text(dto.CodigoEnvio).Bold().FontSize(16);
                                col.Item().AlignRight().Text($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}").FontSize(10);
                            });
                        });
                        column.Item().PaddingVertical(5).LineHorizontal(1);
                    });

                    // ─── Content ──────────────────────────────
                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        column.Spacing(8);

                        // Sección: Datos del Envío
                        column.Item().Text("Datos del Envío").Bold().FontSize(14);
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            void AddRow(string label, string value)
                            {
                                table.Cell()
                                    .BorderBottom(1)
                                    .BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten2)
                                    .Background(QuestPDF.Helpers.Colors.Grey.Lighten3)
                                    .Padding(6)
                                    .Text(label).Bold().FontSize(10);

                                table.Cell()
                                    .BorderBottom(1)
                                    .BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten2)
                                    .Padding(6)
                                    .Text(value).FontSize(10);
                            }

                            AddRow("Código:", dto.CodigoEnvio);
                            AddRow("Remitente:", dto.Remitente);
                            AddRow("Destinatario:", dto.Destinatario);
                            AddRow("Origen:", dto.CiudadOrigen);
                            AddRow("Destino:", dto.CiudadDestino);
                            AddRow("Peso:", $"{dto.Peso:N2} kg");
                            AddRow("Costo:", dto.Costo.ToString("C", CultureInfo.CurrentCulture));
                            AddRow("Estado:", dto.Estado);
                            AddRow("Fecha Registro:", dto.FechaRegistro.ToString("dd/MM/yyyy"));
                        });
                    });

                    // ─── Footer ───────────────────────────────
                    page.Footer().Row(row =>
                    {
                        row.RelativeItem().AlignLeft()
                            .Text("Documento generado automáticamente").FontSize(9).Italic();
                        row.RelativeItem().AlignRight()
                            .Text(text =>
                            {
                                text.Span("Página ").FontSize(9);
                                text.CurrentPageNumber().FontSize(9);
                                text.Span(" de ").FontSize(9);
                                text.TotalPages().FontSize(9);
                            });
                    });
                });
            });

            return document.GeneratePdf();
        }

        public async Task<(Guid id, string estado)> SolicitarExportacionAsync(string tipoExportacion)
        {
            if (tipoExportacion != "Excel" && tipoExportacion != "Zip")
                throw new ArgumentException("El tipo de exportación debe ser 'Excel' o 'Zip'");

            var exportacion = new Exportacion
            {
                IdExportacion = Guid.NewGuid(),
                FechaSolicitud = DateTime.Now,
                Estado = "Pendiente",
                TipoExportacion = tipoExportacion   // 👈 ahora se guarda en la tabla
            };

            await _exportacionesRepository.RegistrarExportacionAsync(exportacion);

            await _rabbitMqPublisher.PublishExportMessageAsync(exportacion.IdExportacion);

            return (exportacion.IdExportacion, exportacion.Estado);
        }

        public async Task<(byte[] archivo, string contentType, string nombre)> DescargarExportacionAsync(Guid id)
        {
            var exportacion = await _exportacionesRepository.ObtenerPorIdAsync(id);

            if (exportacion == null)
                throw new ArgumentException("No existe la exportación solicitada");

            if (exportacion.Estado != "Completado" || string.IsNullOrEmpty(exportacion.RutaArchivo))
                throw new InvalidOperationException("La exportación aún no está lista");

            var filePath = exportacion.RutaArchivo;
            var contentType = exportacion.TipoExportacion == "Excel"
                ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                : "application/zip";

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return (fileBytes, contentType, Path.GetFileName(filePath));
        }

        public async Task<List<EnvioReporteDto>> ObtenerDatosReporteAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _enviosRepository.ObtenerEnviosPorRangoAsync(fechaInicio, fechaFin);
        }


        // Obtener todos los envíos
        public async Task<List<EnvioResponseDto>> GetAllAsync()
        {
            var envios = await _enviosRepository.GetAllAsync();
            return _mapper.Map<List<EnvioResponseDto>>(envios);
        }

        // Obtener envío por ID
        public async Task<EnvioResponseDto?> GetByIdAsync(int id)
        {
            var envio = await _enviosRepository.GetByIdAsync(id);
            return envio == null ? null : _mapper.Map<EnvioResponseDto>(envio);
        }

        // Insertar nuevo envío
        public async Task<EnvioResponseDto> InsertAsync(EnvioCreateDto dto)
        {
            var envio = _mapper.Map<Envio>(dto);
            await _enviosRepository.AddAsync(envio);
            await _enviosRepository.SaveChangesAsync();
            return _mapper.Map<EnvioResponseDto>(envio);
        }

        // Actualizar envío
        public async Task UpdateAsync(int id, EnvioUpdateDto dto)
        {
            var envio = await _enviosRepository.GetByIdAsync(id);
            if (envio == null) throw new KeyNotFoundException("Envío no encontrado");

            _mapper.Map(dto, envio);
            await _enviosRepository.UpdateAsync(envio);
            await _enviosRepository.SaveChangesAsync();
        }

        // Eliminar envío
        public async Task DeleteAsync(int id)
        {
            await _enviosRepository.DeleteAsync(id);
            await _enviosRepository.SaveChangesAsync();
        }

        // Reporte por rango de fechas
        public async Task<List<EnvioResponseDto>> GetByDateRangeAsync(DateTime inicio, DateTime fin)
        {
            var envios = await _enviosRepository.GetByDateRangeAsync(inicio, fin);
            return _mapper.Map<List<EnvioResponseDto>>(envios);
        }

        // Resumen general
        public async Task<EnvioResumenDto> GetResumenAsync(DateTime inicio, DateTime fin)
        {
            var resumen = await _enviosRepository.GetResumenAsync(inicio, fin);
            return new EnvioResumenDto
            {
                TotalEnvios = resumen.totalEnvios,
                PesoTotal = resumen.pesoTotal,
                CostoTotal = resumen.costoTotal,
                EnviosPorEstado = resumen.enviosPorEstado
            };
        }
    }
}
