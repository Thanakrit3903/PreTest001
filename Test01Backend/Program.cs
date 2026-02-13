using Microsoft.EntityFrameworkCore;
using Test01Backend.Data;

// เพิ่มบรรทัดนี้เพื่ออนุญาตให้ส่ง DateTime แบบปกติเข้า PostgreSQL ได้
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
var builder = WebApplication.CreateBuilder(args);

// 1. ต่อ DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. เปิด CORS ให้ Angular เรียกหาได้
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAngular", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();
var app = builder.Build();

app.UseCors("AllowAngular");
app.MapControllers();
app.Run();