using Microsoft.AspNetCore.Mvc;

namespace webapi6.Controllers;

[ApiController]
[Route("api/[controller]")]     //enrutamiento a nivel de controlador
public class HelloWorldController : ControllerBase
{
    private readonly ILogger<HelloWorldController> _logger;
    IHelloWorldService helloworldservice;       //recibiendo la dependencia de HElloWorldService

    //el contructor recibe las instancias que el inyector ha creado
    public HelloWorldController(IHelloWorldService helloworld, ILogger<HelloWorldController> logger)
    {
        _logger = logger;
        helloworldservice = helloworld;
    }

    //metodo GET
    [HttpGet]
    public IActionResult Get()
    {
        _logger.LogInformation("retornando el saludo de HelloWorld");
        return Ok(helloworldservice.GetHelloWorld());   //devolver la info. de HelloWorldService
    }
}