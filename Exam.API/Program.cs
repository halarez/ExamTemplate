
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

using Exam.DAL.Data;
using Exam.DAL.Repositories;

using Exam.BLL.Interfaces;
using Exam.BLL.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Controllers
builder.Services.AddControllers();

// 2. Add OpenAPI
builder.Services.AddOpenApi();

// 3. Configure Database (SQLite)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// 4. Register Repository
builder.Services.AddScoped<IRegisterRepository, RegisterRepository>();

// 5. Register Service
builder.Services.AddScoped<IRegisterService, RegisterService>();

var app = builder.Build();

// 6. Create Database if it does not exist
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// 7. Configure Scalar and OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// 8. Map Controllers
app.MapControllers();

// 9. Run Application
app.Run();
