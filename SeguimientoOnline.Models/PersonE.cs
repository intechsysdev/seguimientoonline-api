using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeguimientoOnline.Models
{
    public class PersonE
    {
        public int IDPerson { get; set; }
        public string? NamePerson { get; set; }
        public string? PhonePerson { get; set; }
        public string? EmailPerson { get; set; }
        public Guid IDUser { get; set; }
        public int IDProfile { get; set; }

    }
}
