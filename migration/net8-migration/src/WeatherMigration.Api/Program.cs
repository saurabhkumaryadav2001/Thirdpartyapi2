using Microsoft.Extensions.Options;
using WeatherMigration.Api.Clients;
using WeatherMigration.Api.Configuration;
using WeatherMigration.Api.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOptions<WeatherApiOptions>()
    .Bind(builder.Configuration.GetSection(WeatherApiOptions.SectionName))
    .Validate(o => Uri.TryCreate(o.BaseUrl, UriKind.Absolute, out _), "WeatherApi:BaseUrl must be absolute.")
    .Validate(o => o.TimeoutSeconds is >= 1 and <= 60, "TimeoutSeconds must be 1-60.")
    .ValidateOnStart();
builder.Services.AddHttpClient<IWeatherApiClient, WeatherApiClient>((sp, client) =>
{
    var o = sp.GetRequiredService<IOptions<WeatherApiOptions>>().Value;
    client.BaseAddress = new Uri(o.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(o.TimeoutSeconds);
});
builder.Services.AddScoped<WeatherService>();
var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.MapControllers();
app.Run();