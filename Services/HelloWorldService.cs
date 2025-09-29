public class HelloWorldService : IHelloWorldService
{
    //metodo que cumple con el contrato
    public string GetHelloWorld()
    {
        return "Hello World !!";
    }

    //metodo que no cumple con el contrato
    public string GetHello()
    {
        return "Hola !!";
    }
}

//La interface es un tipo de contrato que los metodos deben de cumplir con la inyeccion de dependencias
public interface IHelloWorldService
{
    string GetHelloWorld();
}
