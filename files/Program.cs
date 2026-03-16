using NetworkTrafficMonitor.Services;

var builder = WebApplicationBuilder.CreateBuilder(args);

// Servisler ekle
builder.Services.AddControllers();
builder.Services.AddScoped<PacketCaptureService>();

// Swagger/OpenAPI desteği
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS yapılandırması
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

var app = builder.Build();

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Hoş geldin mesajı
app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        message = "Ağ Trafiği İzleme Servisi - Hoş Geldiniz!",
        version = "1.0.0",
        endpoints = new
        {
            devices = "/api/traffic/devices",
            start = "/api/traffic/start?deviceIndex=0",
            stop = "/api/traffic/stop",
            packets = "/api/traffic/packets?limit=100",
            statistics = "/api/traffic/statistics",
            ipSummary = "/api/traffic/ip-summary",
            swagger = "/swagger/index.html"
        }
    });
});

app.Run();
