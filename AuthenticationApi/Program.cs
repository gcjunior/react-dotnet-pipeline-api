using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AuthenticationApi.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using AuthenticationApi.Models.Entities;
using AuthenticationApi.Mapping;
using AuthenticationApi.Services;
using AutoMapper;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultDatabase")));

builder.Services.AddControllers(); // Ensure controllers are added if using MVC/API controllers

builder.Services.AddSwaggerGen(); // Registers the Swagger generator service

builder.Services.AddHealthChecks();

// JWT Token service
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        var key = builder.Configuration["Jwt:Key"];

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
        };

        // 🔥 Interceptar erros JWT aqui
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                if (!context.Response.HasStarted)
                {
                    context.HandleResponse();
                    context.Response.Clear();
                    context.Response.ContentType = "application/json";

                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = "unauthorized",
                        message = "You must be authenticated to access this resource"
                    });
                }
            },

            OnForbidden = async context =>
            {
                if (!context.Response.HasStarted)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;

                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = "forbidden",
                        message = "You do not have permission to access this resource"
                    });
                }
            },

            OnAuthenticationFailed = async context =>
            {
                if (!context.Response.HasStarted)
                {
                    context.NoResult();

                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;

                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = "invalid_token",
                        message = "Token invalid or expired"
                    });
                }
            }
        };

        // options.Events = new JwtBearerEvents
        // {
        //     OnChallenge = context =>
        //     {
        //         context.HandleResponse(); // stop default 401
        //         context.Response.Redirect("/api/auth/status");
        //         return Task.CompletedTask;
        //     }
        // };
    });

// AddScoped for services that should be created once per request
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IProjectUserService, ProjectUserService>();

// Singleton registration for AutoMapper with a custom configuration create only once
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MappingProfile>();
});

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features
            .Get<IExceptionHandlerFeature>()?.Error;

        context.Response.ContentType = "application/json";

        if (exception is DomainException domainEx)
        {
            context.Response.StatusCode = 400; // Bad Request
            await context.Response.WriteAsJsonAsync(new
            {
                error = domainEx.Message
            });
        }
        else
        {
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Internal server error"
            });
        }
    });
});

// Middleware
app.UseAuthentication();   // MUST come before UseAuthorization
app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Enables middleware to serve the generated OpenAPI JSON document
    app.UseSwaggerUI(); // Enables middleware to serve the Swagger UI (HTML, JS, CSS, etc.)
}

app.UseHttpsRedirection();

// This line maps the controllers and sets up attribute routing. Middleware for controllers must be registered before this line.
app.MapControllers();

app.MapGet("/", () => "16"); // This line defines the route

// test endpoint to check database connectivity. You can remove this in production.
app.MapGet("/db-test", async (IConfiguration config) =>
{
    var connectionString = config.GetConnectionString("DefaultDatabase");

    try
    {
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        return Results.Ok("Database connection successful!");
    }
    catch (Exception ex)
    {
        return Results.Problem($"Database connection failed: {ex.Message}");
    }
});

app.MapHealthChecks("/health"); //https://localhost:port/health

app.Run();
