var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//inyeccion de dependencias
// builder.Services.AddScoped<IHelloWorldService, HelloWorldService>();     //primera opcion
builder.Services.AddScoped<IHelloWorldService>(p => new HelloWorldService());       //segunda opcion, mejor opcion
//Inyeccion de dependencias de Tareas y Categorias
builder.Services.AddScoped<ICategoriaService, CategoriaService>();  
builder.Services.AddScoped<ITareaService, TareasService>();

var app = builder.Build();      //constructor

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// app.UseWelcomePage();

app.UseTimeCustomMiddleware();

app.MapControllers();

app.Run();
