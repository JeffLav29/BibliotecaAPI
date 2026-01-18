using Microsoft.EntityFrameworkCore;
using BibliotecaDesdeCero.Models;
using BibliotecaDesdeCero.Data;



var builder = WebApplication.CreateBuilder(args);



//Añadimos los controllers para usarlos
builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("CadenaSQL");

builder.Services.AddDbContext<BibliotecaContext>(options =>
    options.UseSqlServer(connectionString));

//Preparamos la interfaz visual
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
