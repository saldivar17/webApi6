using Microsoft.AspNetCore.Mvc;
using webapi.Models;

namespace webapi6.Controllers;

[Route("api/[controller]")]
public class CategoriaController : ControllerBase
{
    ICategoriaService categoriaService;     //se recibe el servicio (se recibi la interfaz de servicio ya es la que tiene toda la logica)

    public CategoriaController(ICategoriaService service)
    {
        categoriaService = service;
    }

    //metodo GET
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(categoriaService.Get());
    }

    //metodo Post
    [HttpPost]
    public IActionResult Post([FromBody] Categoria categoria)
    {
        categoriaService.Save(categoria);
        return Ok();
    }

    //metodo Put
    [HttpPut("{id}")]
    public IActionResult Put(Guid id, [FromBody] Categoria categoria)
    {
        categoriaService.Update(id, categoria);
        return Ok();
    }

    //metodo Delete
    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        categoriaService.Delete(id);
        return Ok();
    }
}