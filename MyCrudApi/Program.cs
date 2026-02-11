using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Setup Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(connectionString));

var app = builder.Build();

// Panggil Endpoints dari file terpisah
app.MapProductEndpoints();

// Database Auto-Migration
using (var scope = app.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run();