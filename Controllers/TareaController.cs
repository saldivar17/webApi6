using Microsoft.AspNetCore.Mvc;
using webapi.Models;

[Route("api/[controller]")]
public class TareaController : ControllerBase
{
    ITareaService tareaService;     //inyectores de dependencias de servicio
    public TareaController(ITareaService service)
    {
        tareaService = service;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(tareaService.Get());
    }

    //Metodo Post
    [HttpPost]
    public IActionResult Post([FromBody] Tarea tarea)
    {
        tareaService.Save(tarea);
        return Ok();
    }

    //metodo Put
    [HttpPut]
    public IActionResult Put(Guid id, [FromBody] Tarea tarea)
    {
        tareaService.Update(id, tarea);
        return Ok();
    }

    //metodo Delete
    [HttpDelete]
    public IActionResult Delete(Guid id)
    {
        tareaService.Delete(id);
        return Ok();
    }
}