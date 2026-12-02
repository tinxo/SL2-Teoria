using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Esto es persistencia con un archivo de texto
// string path = Path.Combine(AppContext.BaseDirectory, "pasajeros.txt");
// builder.Services.AddScoped<IPasajeroRepository>(provider => new PasajeroRepositoryArchivo(path));
// ---------------------------------------------

// Esto es persistencia con Entity Framework
string connectionString = builder.Configuration.GetConnectionString("CheckInDb")
    ?? "Data Source=checkin.db";
builder.Services.AddDbContext<CheckInDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<IPasajeroRepository, PasajeroRepositoryEF>();

builder.Services.AddScoped<PasajeroService>();
builder.Services.AddScoped<CheckInService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CheckInDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
