using Microsoft.EntityFrameworkCore;
using modul7_api_siakad.Data;
using modul7_api_siakad.Services;

var builder = WebApplication.CreateBuilder(args);

// Database PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// HTTP Client ke API Mahasiswa (URL dari config, BUKAN hardcode!)
builder.Services.AddHttpClient<IMahasiswaApiService, MahasiswaApiService>(client =>
{
    var baseUrl = builder.Configuration["ExternalApis:MahasiswaApiUrl"];
    client.BaseAddress = new Uri(baseUrl!);
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Fix circular reference
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Services
builder.Services.AddScoped<ISinkronisasiService, SinkronisasiService>();

// Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "SIAKAD - API Keuangan",
        Version = "v1",
        Description = "API Keuangan Universitas dengan sinkronisasi data dari API Mahasiswa"
    });
    // Tampilkan XML comments di Swagger
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// Auto migrate saat startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "SIAKAD Keuangan API v1");
    c.RoutePrefix = string.Empty; // Swagger jadi homepage
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();