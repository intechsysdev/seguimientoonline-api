using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeguimientoOnline.Models
{
    public class ProfileE
    {
        public int IDProfile { get; set; }
        public string? NameProfile { get; set; }
        public int ParentProfileID { get; set; }
        public string? PathProfile { get; set; }
    }
}
