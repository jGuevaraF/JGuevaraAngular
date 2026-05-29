using DL;
using ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BL
{
    public class Usuario
    {
        private readonly DsanchezProgramacionNcapasContext _context;
        public Usuario(DsanchezProgramacionNcapasContext context)
        {
            _context = context;
        }

        public ML.Result GetAll()
        {
            ML.Result result = new ML.Result();

            try
            {

                var query = (from usuario in _context.Usuarios

                             join direccion in _context.Direccions
                                 on usuario.Id equals direccion.IdUsuario into dirGroup
                             from direccion in dirGroup.DefaultIfEmpty()

                             join colonia in _context.Colonia
                                 on direccion.IdColonia equals colonia.IdColonia into colGroup
                             from colonia in colGroup.DefaultIfEmpty()

                             join municipio in _context.Municipios
                                 on colonia.IdMunicipio equals municipio.IdMunicipio into munGroup
                             from municipio in munGroup.DefaultIfEmpty()

                             join estado in _context.Estados
                                 on municipio.IdEstado equals estado.IdEstado into estGroup
                             from estado in estGroup.DefaultIfEmpty()

                             where
                                 (string.IsNullOrEmpty("") || usuario.Nombre.Contains("")) &&
                                 (string.IsNullOrEmpty("") || usuario.ApellidoPaterno.Contains("")) &&
                                 (string.IsNullOrEmpty("") || usuario.ApellidoMaterno.Contains(""))
                             //(0 == 0 || usuario.IdRol == 1)

                             select new
                             {
                                 usuario.Id,
                                 usuario.Nombre,
                                 usuario.ApellidoPaterno,
                                 usuario.ApellidoMaterno,
                                 usuario.Telefono,
                                 usuario.Email,
                                 usuario.UserName,
                                 usuario.Password,
                                 usuario.Sexo,
                                 usuario.Celular,
                                 FechaNacimiento = usuario.FechaNacimiento.HasValue
                                     ? usuario.FechaNacimiento.Value.ToString("dd-MM-yyyy")
                                     : null,
                                 usuario.Curp,
                                 usuario.IdRol,
                                 usuario.ImageUser,
                                 usuario.Status,

                                 IdDireccion = direccion != null ? direccion.IdDireccion : 0,
                                 direccion.Calle,
                                 direccion.NumeroExterior,
                                 direccion.NumeroInterior,

                                 IdColonia = colonia != null ? colonia.IdColonia : 0,
                                 colonia.CodigoPostal,

                                 IdMunicipio = municipio != null ? municipio.IdMunicipio : 0,
                                 IdEstado = estado != null ? estado.IdEstado : 0
                             }).ToList();

                if (query.Count > 0)
                {
                    result.Objects = new List<object>();

                    foreach (var item in query)
                    {
                        ML.Usuario usuario = new ML.Usuario();
                        usuario.Rol = new ML.Rol();
                        usuario.Direccion = new ML.Direccion();
                        usuario.Direccion.Colonia = new ML.Colonia();
                        usuario.Direccion.Colonia.Municipio = new ML.Municipio();
                        usuario.Direccion.Colonia.Municipio.Estado = new ML.Estado();

                        usuario.IdUsuario = item.Id;
                        usuario.Nombre = item.Nombre;
                        usuario.ApellidoPaterno = item.ApellidoPaterno;
                        usuario.ApellidoMaterno = item.ApellidoMaterno;

                        usuario.Rol.IdRol = item.IdRol ?? 0;
                        usuario.Direccion.IdDireccion = item.IdDireccion;
                        usuario.Direccion.Calle = item.Calle;
                        usuario.Direccion.NumeroExterior = item.NumeroExterior;
                        usuario.Direccion.NumeroInterior = item.NumeroInterior;

                        usuario.Direccion.Colonia.IdColonia = item.IdColonia;
                        usuario.Direccion.Colonia.Municipio.IdMunicipio = item.IdMunicipio;
                        usuario.Direccion.Colonia.Municipio.Estado.IdEstado = item.IdEstado;

                        result.Objects.Add(usuario);
                    }

                    result.Correct = true;


                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No hay usuarios";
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

        public ML.Result GetById(int idUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {

                var item = (from usuario in _context.Usuarios

                            join direccion in _context.Direccions
                                on usuario.Id equals direccion.IdUsuario into dirGroup
                            from direccion in dirGroup.DefaultIfEmpty()

                            join colonia in _context.Colonia
                                on direccion.IdColonia equals colonia.IdColonia into colGroup
                            from colonia in colGroup.DefaultIfEmpty()

                            join municipio in _context.Municipios
                                on colonia.IdMunicipio equals municipio.IdMunicipio into munGroup
                            from municipio in munGroup.DefaultIfEmpty()

                            join estado in _context.Estados
                                on municipio.IdEstado equals estado.IdEstado into estGroup
                            from estado in estGroup.DefaultIfEmpty()

                            where
                                (usuario.Id == idUsuario)

                            select new
                            {
                                usuario.Id,
                                usuario.Nombre,
                                usuario.ApellidoPaterno,
                                usuario.ApellidoMaterno,
                                usuario.Telefono,
                                usuario.Email,
                                usuario.UserName,
                                usuario.Password,
                                usuario.Sexo,
                                usuario.Celular,
                                FechaNacimiento = usuario.FechaNacimiento.HasValue
                                    ? usuario.FechaNacimiento.Value.ToString("dd-MM-yyyy")
                                    : null,
                                usuario.Curp,
                                usuario.IdRol,
                                usuario.ImageUser,
                                usuario.Status,

                                IdDireccion = direccion != null ? direccion.IdDireccion : 0,
                                direccion.Calle,
                                direccion.NumeroExterior,
                                direccion.NumeroInterior,

                                IdColonia = colonia != null ? colonia.IdColonia : 0,
                                colonia.CodigoPostal,

                                IdMunicipio = municipio != null ? municipio.IdMunicipio : 0,
                                IdEstado = estado != null ? estado.IdEstado : 0
                            }).SingleOrDefault();

                if (item != null)
                {
                    ML.Usuario usuario = new ML.Usuario();
                    usuario.Rol = new ML.Rol();
                    usuario.Direccion = new ML.Direccion();
                    usuario.Direccion.Colonia = new ML.Colonia();
                    usuario.Direccion.Colonia.Municipio = new ML.Municipio();
                    usuario.Direccion.Colonia.Municipio.Estado = new ML.Estado();

                    usuario.IdUsuario = item.Id;
                    usuario.Nombre = item.Nombre;
                    usuario.ApellidoPaterno = item.ApellidoPaterno;
                    usuario.ApellidoMaterno = item.ApellidoMaterno;

                    usuario.Rol.IdRol = item.IdRol ?? 0;
                    usuario.Direccion.IdDireccion = item.IdDireccion;
                    usuario.Direccion.Calle = item.Calle;
                    usuario.Direccion.NumeroExterior = item.NumeroExterior;
                    usuario.Direccion.NumeroInterior = item.NumeroInterior;

                    usuario.Direccion.Colonia.IdColonia = item.IdColonia;
                    usuario.Direccion.Colonia.Municipio.IdMunicipio = item.IdMunicipio;
                    usuario.Direccion.Colonia.Municipio.Estado.IdEstado = item.IdEstado;

                    result.Object = usuario;

                    result.Correct = true;


                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No hay usuarios";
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
