using CRUDData.Modelo;
using Microsoft.AspNetCore.Mvc;

public class UsuarioController : Controller
{
    private readonly UsuariosDATA _usuariosdata;

    public UsuarioController(UsuariosDATA usuariosDATA)
    {
        _usuariosdata = usuariosDATA;
    }

    // Primera página para crear usuario
    [HttpGet]
    public IActionResult Usuarios()
    {
        return View();
    }

    // Procesa creación de usuario
    [HttpPost]
    public async Task<IActionResult> Crear(Usuario usuario)
    {
        if (ModelState.IsValid)
        {
            bool result = await _usuariosdata.Agregar(usuario);
            if (result)
                return RedirectToAction("GestionUsuarios");
            else
                ModelState.AddModelError("", "Error al agregar usuario.");
        }
        return View(usuario);
    }

    // Segunda página para mostrar lista de usuarios
    [HttpGet]
    public async Task<IActionResult> GestionUsuarios()
    {
        var lista = await _usuariosdata.Consultar();
        return View(lista);
    }

    // Mostrar formulario para editar usuario
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var lista = await _usuariosdata.Consultar();
        var usuario = lista.Find(u => u.Id == id);
        if (usuario == null)
            return NotFound();
        return View(usuario);
    }

    // Procesar modificación
 
   [HttpPost]
    public async Task<IActionResult> Modificar(Usuario usuario)
    {
        if (ModelState.IsValid)
        {
            bool result = await _usuariosdata.Modificar(usuario);
            if (result)
            {
                TempData["Mensaje"] = "Usuario actualizado correctamente.";
                return RedirectToAction("GestionUsuarios");
            }
            ModelState.AddModelError("", "Error al actualizar el usuario.");
        }

        var usuarios = await _usuariosdata.Consultar();
        return View("GestionUsuarios", usuarios);
    }




    // Eliminar usuario
    [HttpGet]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _usuariosdata.Eliminar(id);
        return RedirectToAction("GestionUsuarios");
    }
}
