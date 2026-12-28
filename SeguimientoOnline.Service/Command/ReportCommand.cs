using SeguimientoOnline.DataBase;
using SeguimientoOnline.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeguimientoOnline.Service.Command
{
    public interface IReportCommand
    {
        int Insert(ReportE item);
        int Insert_Encuesta(DatosFormularioE item);
    }
    public class ReportCommand : IReportCommand
    {
        private readonly ApplicationDbContext _context;

        public ReportCommand(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public int Insert(ReportE item)
        {
            int result = 0;
            try
            {
                item.CreatedDate = DateTime.Now;
                _context.Reports.Add(item);
                result = _context.SaveChanges();
            }
            catch (Exception ex)
            {
                result = -1;
                throw new Exception(ex.Message);
            }
            return result;
        }

        public int Insert_Encuesta(DatosFormularioE item)
        {
            int result = 0;
            try
            {
                _context.datos_formulario.Add(item);
                result = _context.SaveChanges();
            }
            catch (Exception ex)
            {
                result = -1;
                throw new Exception(ex.Message);
            }
            return result;
        }
    }
}
