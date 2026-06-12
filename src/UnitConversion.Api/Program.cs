using UnitConversion.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IUnitRegistry, InMemoryUnitRegistry>();
builder.Services.AddSingleton<ConversionService>();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.MapControllers();

app.Run();

public partial class Program;
