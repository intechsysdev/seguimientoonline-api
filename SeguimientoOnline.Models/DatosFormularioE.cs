using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeguimientoOnline.Models
{
    public class DatosFormularioE
    {
        [Key]
        public int id { get; set; }
        public string? usuario { get; set; }
        public string? cedula { get; set; }
        public string? manufacture { get; set; }
        public string? estado { get; set; }
        public string? simcard { get; set; }
        public string? numcel { get; set; }
        public string? distrito { get; set; }
        public string? modelo { get; set; }
        public string? imei { get; set; }
        public string? costo { get; set; }
        public string? canal { get; set; }
        public string? entregables { get; set; }
        public DateTime fecha { get; set; }
        public string? usuario_edit { get; set; }
        public byte[]? pdf { get; set; }

    }

    public class DatosFormularioDto
    {
        [Key]
        public int id { get; set; }
        public string? usuario { get; set; }
        public string? cedula { get; set; }
        public string? manufacture { get; set; }
        public string? estado { get; set; }
        public string? simcard { get; set; }
        public string? numcel { get; set; }
        public string? distrito { get; set; }
        public string? modelo { get; set; }
        public string? imei { get; set; }
        public string? costo { get; set; }
        public string? canal { get; set; }
        public string? entregables { get; set; }
        public DateTime fecha { get; set; }
        public string? usuario_edit { get; set; }
        public string pdf { get; set; }

    }
}
