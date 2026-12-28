using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeguimientoOnline.Models
{
    public class ReportE
    {
        [Key]
        public int ReportId { get; set; }
        public string? NameReport { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public string? BodyParams { get; set; }
    }
}
