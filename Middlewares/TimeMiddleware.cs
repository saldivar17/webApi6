public class TimeMiddleware
{
    //nos permitira llamar al siguiente middlewares
    readonly RequestDelegate next;

    //constructor
    public TimeMiddleware(RequestDelegate nextRequest)
    {
        next = nextRequest;
    }

    //toda la info. del request esta en el HttpContext y pasa al context
    public async Task Invoke(HttpContext context)
    {
        await next(context);        //agrega el middleware anterior

        //Luego agrega nuestro Middlwares
        //Query.Any() -> verificar si existe un parametro "time" en la URL
        if (context.Request.Query.Any(p => p.Key == "time"))
        {
            await context.Response.WriteAsync(DateTime.Now.ToShortTimeString());
        }
    }
}

//class para crear el name del middlewares a utilizar
public static class TimeMiddlewareExtension
{
    //recibimos el IApplicationBuilder y lo revolvemos con el nuevo Moddleware agregado
    public static IApplicationBuilder UseTimeCustomMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<TimeMiddleware>();
    }
}

//Tiempo de vida del objeto en cada solicitud
// ================================================
//Transient -> Siempre sera distinta en cada solicitud.
//Scoped -> Siempre sera el mismo en cada solicitud.
//Singleton -> Siempre sera el mismo para todas las solicitud.