using BDBlockedCountriesApi.BackgroundServices;
using BDBlockedCountriesApi.Repositories;
using BDBlockedCountriesApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IBlockedCountriesRepository, InMemoryBlockedCountriesRepository>();
builder.Services.AddSingleton<IBlockedAttemptsLogRepository, InMemoryBlockedAttemptsLogRepository>();

builder.Services.AddHttpClient("IpApiCo", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["IpApiCo:BaseUrl"]);
    client.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddTransient<IGeoService, IpApiCoGeoService>();

builder.Services.AddHostedService<TemporalUnblockHostedService>();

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
