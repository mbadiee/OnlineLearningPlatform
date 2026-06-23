using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OnlineLearning.Application.Features.Courses.Commands.CreateCourse;
using OnlineLearning.Application.Interfaces;
using OnlineLearning.Infrastructure.Features.Auth.Commands.Register;
using OnlineLearning.Infrastructure.Features.Courses.Commands.CreateCourse;
using OnlineLearning.Infrastructure.Data;
using OnlineLearning.Infrastructure.Services;
using Serilog;
using System.Text;

// Serilog را قبل از ساخت builder تنظیم می‌کنیم
// دلیل: اگر خود builder خطا بدهد، هنوز لاگ داشته باشیم
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .Build())
    .CreateLogger();

try
{
    Log.Information("شروع راه‌اندازی برنامه OnlineLearning API");

    var builder = WebApplication.CreateBuilder(args);

    // جایگزینی سیستم لاگ پیش‌فرض ASP.NET با Serilog
    builder.Host.UseSerilog((context, services, configuration) =>
        configuration.ReadFrom.Configuration(context.Configuration));

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();

    // Swagger با پشتیبانی از Bearer Token
    builder.Services.AddSwaggerGen(c =>
    {
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "توکن JWT را اینجا وارد کنید. مثال: Bearer eyJhbGci..."
        });
        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });

    // Database
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    // JWT Authentication
    var jwtKey = builder.Configuration["Jwt:Key"]!;
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
            };
        });

    builder.Services.AddAuthorization();

    // Services
    builder.Services.AddScoped<IJwtService, JwtService>();
    builder.Services.AddScoped<IAuthService, AuthService>();
    builder.Services.AddScoped<ICourseService, CourseService>();
    builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

    // MediatR — Commands/Queries از Application، Handler ها از Infrastructure
    builder.Services.AddMediatR(cfg =>
    {
        cfg.RegisterServicesFromAssembly(typeof(CreateCourseCommand).Assembly);  // Application
        cfg.RegisterServicesFromAssembly(typeof(CreateCourseHandler).Assembly);  // Infrastructure
    });

    var app = builder.Build();

    // اجرای Migration ها به صورت خودکار هنگام startup
    // مفید برای Docker: دیتابیس را خودکار آپدیت می‌کند
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
        Log.Information("Migration های دیتابیس با موفقیت اجرا شدند");
    }

    // لاگ هر HTTP Request به صورت خودکار
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} → {StatusCode} ({Elapsed:0.0000} ms)";
    });

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    Log.Information("برنامه با موفقیت راه‌اندازی شد");
    app.Run();
}
catch (Exception ex)
{
    // اگر برنامه در startup کرش کند، خطا را لاگ می‌کنیم
    Log.Fatal(ex, "برنامه به دلیل خطای غیرمنتظره متوقف شد");
}
finally
{
    // همیشه قبل از بسته شدن، لاگ‌های باقی‌مانده را flush می‌کنیم
    Log.CloseAndFlush();
}
