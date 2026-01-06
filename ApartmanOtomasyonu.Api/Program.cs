using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using ApartmanOtomasyonu.Infrastructure;
using ApartmanOtomasyonu.Application;
using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore; // Eklendi

// ... (aradaki kodlar aynı kalsın diye replace aralığını daraltacağım, sadece baş ve dbContext satırını değiştireceğim)

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Apartman Otomasyonu API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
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
            new string[] {}
        }
    });
});

// Layer Dependencies
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

// Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "ApartmanOtomasyonu",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "ApartmanOtomasyonuUsers",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "super_secret_key_12345_must_be_long_enough"))
        };
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger"));

// Seed Database
using (var scope = app.Services.CreateScope())
{
    await ApartmanOtomasyonu.Infrastructure.Persistence.DatabaseSeeder.SeedAsync(scope.ServiceProvider);
}


// VERİTABANI GÜNCELLEME (Migration Workaround)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApartmanOtomasyonu.Infrastructure.Persistence.ApplicationDbContext>();
    try
    {
        // Contracts tablosuna IsApproved sütunu ekle (Eğer yoksa)
        var connection = dbContext.Database.GetDbConnection();
        connection.Open();
        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"
                DO $$
                BEGIN
                    -- Contracts Update
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns 
                                   WHERE table_name='Contracts' AND column_name='IsApproved') THEN
                        ALTER TABLE ""Contracts"" ADD COLUMN ""IsApproved"" boolean NOT NULL DEFAULT false;
                    END IF;

                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns 
                                   WHERE table_name='Contracts' AND column_name='Status') THEN
                        ALTER TABLE ""Contracts"" ADD COLUMN ""Status"" integer NOT NULL DEFAULT 0;
                    END IF;

                    -- Announcements Update
                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns 
                                   WHERE table_name='Announcements' AND column_name='TargetRole') THEN
                        ALTER TABLE ""Announcements"" ADD COLUMN ""TargetRole"" integer NULL;
                    END IF;

                    IF NOT EXISTS (SELECT 1 FROM information_schema.columns 
                                   WHERE table_name='Announcements' AND column_name='TargetUnitId') THEN
                        ALTER TABLE ""Announcements"" ADD COLUMN ""TargetUnitId"" bigint NULL;
                    END IF;
                END
                $$;";
            command.ExecuteNonQuery();

            // Fix Charge types (Set Type=2 for keywords 'Kira')
            command.CommandText = "UPDATE \"Charges\" SET \"Type\" = 2 WHERE (\"Description\" LIKE '%Kira%' OR \"Description\" LIKE '%kira%') AND \"Type\" != 2;";
            command.ExecuteNonQuery();
        }
        connection.Close();
    }
    catch (Exception ex)
    {
        Console.WriteLine("DB Migration Error: " + ex.Message);
        // Hata olsa bile devam et, belki tablo yoktur ensurecreated halleder
    }
}

app.Run();
