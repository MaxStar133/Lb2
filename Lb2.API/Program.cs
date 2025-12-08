using Lb2.DataBase;
using Lb2.DataBase.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрация DbContext 
builder.Services.AddDbContext<ApplicationContext>(
    options => options.UseNpgsql(builder.Configuration.GetConnectionString("Lb2DataBase")));

// Регистрация репозиториев
builder.Services.AddScoped<FileRepository>();
builder.Services.AddScoped<FolderRepository>();

// Настройка CORS для Blazor App
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor",
        policy =>
        {
            policy.WithOrigins("http://localhost:5186") 
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// Использование CORS
app.UseCors("AllowBlazor");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// В Docker можно закомментировать, если не используете HTTPS
//app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();