using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SeguimientoOnline.Models;
using SeguimientoOnline.Service.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SeguimientoOnline.API.Controllers
{
    /// <summary>Registro del uso de los reportes y actas de entrega de equipos.</summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        IReportCommand _reportCommand;

        public ReportsController(IReportCommand reportCommand)
        {
            _reportCommand = reportCommand;
        }

        /// <summary>Registrar la consulta de un reporte</summary>
        /// <remarks>
        /// Guarda qué reporte se consultó, desde qué pantalla (`controllerName` y `actionName`) y con qué
        /// filtros (`bodyParams`).
        ///
        /// La fecha la pone el servidor y `reportId` lo asigna la base de datos: no hace falta enviarlos.
        /// Devuelve `1` si lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(ReportE item)
        {
            return _reportCommand.Insert(item);
        }

        /// <summary>Guardar el acta de entrega de un equipo</summary>
        /// <remarks>
        /// Guarda los datos del equipo entregado y el acta firmada en PDF.
        ///
        /// - `pdf`: el archivo en Base64, **sin** el prefijo `data:application/pdf;base64,`. Es obligatorio.
        /// - `fecha`: con el formato `2026-12-29T10:30:00`.
        /// - `id`: lo asigna la base de datos.
        ///
        /// Cada llamada crea un acta nueva: si la repite, queda dos veces. Si el Base64 no es válido, responde
        /// 500.
        /// </remarks>
        [HttpPost]
        [Route("InsertEncuesta")]
        [ProducesResponseType(200)]
        [ProducesResponseType(typeof(string), 400)]
        public IActionResult InsertEncuesta([FromBody] DatosFormularioDto model)
        {
            if (model == null || string.IsNullOrEmpty(model.pdf))
            {
                return BadRequest("No se recibió el PDF");
            }

            byte[] pdfBytes = Convert.FromBase64String(model.pdf);
            DatosFormularioE itemDB = new DatosFormularioE()
            {
                canal = model.canal,
                imei = model.imei,
                manufacture = model.manufacture,
                cedula = model.cedula,
                costo = model.costo,
                distrito = model.distrito,
                entregables = model.entregables,
                estado = model.estado,
                fecha = model.fecha,
                modelo = model.modelo,
                numcel = model.numcel,
                simcard = model.simcard,
                usuario =   model.usuario,
                usuario_edit = model.usuario_edit,
                pdf = pdfBytes
            };
            int result = _reportCommand.Insert_Encuesta(itemDB);
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "pdfs", "firmaentregadispositivo.pdf");
            System.IO.File.WriteAllBytes(filePath, pdfBytes);
            return Ok(new { message = "PDF guardado exitosamente" });
        }
    }
}
