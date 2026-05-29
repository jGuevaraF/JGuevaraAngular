using DL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Rol
    {
        private readonly DsanchezProgramacionNcapasContext _context;
        public Rol(DsanchezProgramacionNcapasContext context)
        {
            _context = context;
        }

        public ML.Result GetAll()
        {
            ML.Result result = new ML.Result();

            try
            {
                var query = (from rol in _context.Rols
                             select new
                             {
                                 rol.IdRol,
                                 rol.Nombre
                             }).ToList();

                if (query.Count > 0)
                {
                    result.Objects = new List<object>();

                    foreach (var item in query)
                    {
                        ML.Rol rol = new ML.Rol();
                        rol.IdRol = item.IdRol;
                        rol.Nombre = item.Nombre;

                        result.Objects.Add(rol);
                    }

                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No hay roles";
                }

            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }
    }
}
