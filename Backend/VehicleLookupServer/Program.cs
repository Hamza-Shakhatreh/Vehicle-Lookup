using VehicleLookupServer.Interfaces;
using VehicleLookupServer.Models.Settings;
using VehicleLookupServer.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Register HttpClient for VehicleApiService
builder.Services.Configure<VehicleApiSettings>(
    builder.Configuration.GetSection("VehicleApiSettings"));

var vehicleApiSettings = builder.Configuration
    .GetSection("VehicleApiSettings")
    .Get<VehicleApiSettings>();

builder.Services.AddHttpClient<IVehicleApiService, VehicleApiService>(client =>
{
    client.BaseAddress = new Uri(vehicleApiSettings!.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(100);
});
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
