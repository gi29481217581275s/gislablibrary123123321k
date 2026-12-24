using System.Text;
using backend.Data;
using backend.Filters;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiExceptionFilter>();
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Введите JWT токен (без слова Bearer)"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddScoped<IBookingService, BookingService>();

var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey))
    throw new InvalidOperationException("Jwt:Key is not configured. Set it via user-secrets.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "LibraryBookingApi",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "LibraryBookingClient",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

app.MapGet("/info", () => Results.Ok(new
{
    application = "LibraryBookingApi",
    environment = app.Environment.EnvironmentName,
    version = "ЛР11"
}));

// Сидирование учебных пользователей (пароли хешируются) и ресурсов
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = new PasswordHasher<User>();

    var seedUsers = new[]
    {
        new { Login = "reader1", FullName = "Иванов Иван (читатель)", Role = "Reader", Password = "Passw0rd!" },
        new { Login = "librarian1", FullName = "Петрова Анна (библиотекарь)", Role = "Librarian", Password = "Passw0rd!" },
        new { Login = "librarian2", FullName = "Кузнецов Дмитрий (библиотекарь)", Role = "Librarian", Password = "Passw0rd!" },
        new { Login = "manager1", FullName = "Сидоров Олег (заведующий)", Role = "Manager", Password = "Passw0rd!" }
    };

    foreach (var su in seedUsers)
    {
        var user = db.Users.FirstOrDefault(u => u.Login == su.Login);
        if (user is null)
        {
            user = new User { Login = su.Login, FullName = su.FullName, Role = su.Role };
            user.PasswordHash = hasher.HashPassword(user, su.Password);
            db.Users.Add(user);
        }
        else
        {
            user.FullName = su.FullName;
            user.Role = su.Role;
            if (string.IsNullOrEmpty(user.PasswordHash))
                user.PasswordHash = hasher.HashPassword(user, su.Password);
        }
    }

    if (!db.Resources.Any())
    {
        db.Resources.AddRange(
            new Resource { Name = "Книга: Алгоритмы и структуры данных" },
            new Resource { Name = "Книга: Базы данных для инженеров" },
            new Resource { Name = "Рабочее место №12 (у окна)" });
    }

    db.SaveChanges();
}

app.Run();