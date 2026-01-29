using GallangherProbabilityCalculator.Business.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddLogging();


builder.Services.AddScoped<ICalculationService, CalculationService>();


var app = builder.Build();
app.UseHttpsRedirection();
app.MapControllers();
app.UseCors(x=>x.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
app.Run();



