using Microsoft.AspNetCore.Mvc;

namespace webapi6.Controllers;

[ApiController]
[Route("api/[controller]")]     //enrutamiento a nivel de controlador
public class HelloWorldController : ControllerBase
{
    IHelloWorldService helloworldservice;       //recibiendo la dependencia de HElloWorldService

    //el contructor recibe las instancia que el inyector ha creado
    public HelloWorldController(IHelloWorldService helloworld)
    {
        helloworldservice = helloworld;
    }

    //metodo GET
    public IActionResult Get()
    {
        return Ok(helloworldservice.GetHelloWorld());   //devolver la info. de HelloWorldService
    }
}