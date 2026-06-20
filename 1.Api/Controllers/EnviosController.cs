using Examen.Application.Dtos;
using Examen.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Examen.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnviosController : ControllerBase
    {
        private readonly EnviosService _enviosService;

        public EnviosController(EnviosService enviosService)
        {
            _enviosService = enviosService;
        }


        // POST api/envios/csv
        [HttpPost("Loadcsv")]
        [Consumes("multipart/form-data")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> LoadCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No se adjuntó el archivo");

            var ext = Path.GetExtension(file.FileName);
            if (!string.Equals(ext, ".csv", StringComparison.OrdinalIgnoreCase))
                return BadRequest("El archivo debe tener extensión .csv");

            using var reader = new StreamReader(file.OpenReadStream());
            var resultado = await _enviosService.ProcesarCsvAsync(reader);

            return Ok(new
            {
                Procesados = resultado.procesados,
                Errores = resultado.errores,
                DetalleErrores = resultado.detalleErrores
            });
        }



        [HttpGet("enviosExcel")]
        public async Task<IActionResult> GenerarEnviosExcel([FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
        {

            var datos = await _enviosService.ObtenerDatosReporteAsync(fechaInicio, fechaFin);
            var archivo = _enviosService.GenerarExcelEnvios(datos, fechaInicio, fechaFin);
            var fileName = $"ReporteEnvios_{fechaInicio:yyyyMMdd}_{fechaFin:yyyyMMdd}.xlsx"; 
            return File(
                archivo,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }

        [HttpGet("envioPdf/{idEnvio}")]
        public async Task<IActionResult> GenerarEnvioPdf(int idEnvio)
        {
            var archivo = await _enviosService.GenerarPdfEnvioAsync(idEnvio);
            if (archivo is null)
                return NotFound("El envío no existe");

            var fileName = $"Envio_{idEnvio}.pdf";

            return File(
                archivo,
                "application/pdf",
                fileName
            );
        }


        //[HttpPost("solicitar")]
        //public async Task<IActionResult> SolicitarExportacion([FromBody] SolicitarExportacionRequest request)
        //{
        //    try
        //    {
        //        var (id, estado) = await _enviosService.SolicitarExportacionAsync(request.TipoExportacion);
        //        return Ok(new { id, estado });
        //    }
        //    catch (ArgumentException ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}







    }
}
