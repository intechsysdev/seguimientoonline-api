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
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        IReportCommand _reportCommand;

        public ReportsController(IReportCommand reportCommand)
        {
            _reportCommand = reportCommand;
        }

        [HttpPost]
        [Route("Insert")]
        public int Insert(ReportE item)
        {
            return _reportCommand.Insert(item);
        }

        [HttpPost]
        [Route("InsertEncuesta")]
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
