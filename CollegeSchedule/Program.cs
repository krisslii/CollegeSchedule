using CollegeSchedule.Data;
using CollegeSchedule.Middlewares;
using CollegeSchedule.Services;
using Microsoft.EntityFrameworkCore;
using CollegeSchedule.Models;
using CollegeSchedule.DTO;

var builder = WebApplication.CreateBuilder(args);

// Load environment variables from .env file
DotNetEnv.Env.Load();

var connectionString = $"Host={Environment.GetEnvironmentVariable("DB_HOST")};" +
                       $"Port={Environment.GetEnvironmentVariable("DB_PORT")};" +
                       $"Database={Environment.GetEnvironmentVariable("DB_NAME")};" +
                       $"Username={Environment.GetEnvironmentVariable("DB_USER")};" +
                       $"Password={Environment.GetEnvironmentVariable("DB_PASSWORD")}";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IScheduleService, ScheduleService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<ExceptionMiddleware>();
app.UseAuthorization();
app.UseRouting();
app.MapControllers();

// 🌱 SEED DATA: Добавление тестовых данных
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Создаём таблицы если нет
    context.Database.EnsureCreated();

    // Проверяем есть ли данные
    if (!context.StudentGroups.Any())
    {
        Console.WriteLine("⚠️ База данных пуста. Добавляем тестовые данные...");

        // Создаём специальность (если нужна)
        // var specialty = new Specialty { Name = "Информатика" };
        // context.Specialties.Add(specialty);
        // context.SaveChanges();

        // Создаём группу
        var group = new StudentGroup
        {
            GroupName = "ИС-12",
            Course = 1,
            SpecialtyId = 1 // Или создайте специальность сначала
        };
        context.StudentGroups.Add(group);
        context.SaveChanges();

        Console.WriteLine($"✅ Группа создана с ID: {group.GroupId}");
        Console.WriteLine("📝 Теперь добавьте расписание через Swagger или напрямую в БД!");
    }
}

app.Run();