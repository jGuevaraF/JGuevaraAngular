using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JGuevaraAngular.Server.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly BL.Usuario _blUsuario;
        public UsuarioController(BL.Usuario blUsuario)
        {
            _blUsuario = blUsuario;
        }


        [HttpGet]
        [Authorize(Roles = "Administrador")]

        public IActionResult GetAll()
        {
            ML.Result result = _blUsuario.GetAll();
            if (result.Correct)
            {

                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [HttpGet]
        [Route("GetById/{IdUsuario}")]
        public IActionResult GetById(int IdUsuario)
        {
            ML.Result result = _blUsuario.GetById(IdUsuario);

            if (result.Correct)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }

        }


    }
}
