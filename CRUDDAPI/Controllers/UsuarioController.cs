using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CRUDData.Modelo;


namespace CRUDDApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuariosDATA _usuariosdata;

        public UsuarioController(UsuariosDATA usuariosDATA)
        {
            _usuariosdata = usuariosDATA;
        }

        [HttpGet]
        public async Task<IActionResult> Consultar()
        {
            List<Usuario> lista = await _usuariosdata.Consultar();
            return StatusCode(StatusCodes.Status200OK, lista);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] Usuario objeto)
        {
            bool respuesta = await _usuariosdata.Agregar(objeto);
            return StatusCode(StatusCodes.Status200OK, "Usuario Creado Correctamente");
        }

        [HttpPut]
        public async Task<IActionResult> Modificar( Usuario objeto)
        {
            bool respuesta = await _usuariosdata.Modificar(objeto);
            return StatusCode(StatusCodes.Status200OK, "Usuario Actualizado Correctamente");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            bool respuesta = await _usuariosdata.Eliminar(id);
            return StatusCode(StatusCodes.Status200OK, "Usuario Eliminado Correctamente");
        }
    }
}
