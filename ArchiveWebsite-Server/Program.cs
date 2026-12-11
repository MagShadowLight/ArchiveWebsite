using System.Text.Json.Serialization;
using ArchiveWebsite_Server.Context;
using ArchiveWebsite_Server.Data;
using ArchiveWebsite_Server.Extensions;
using ArchiveWebsite_Server.Interfaces;
using ArchiveWebsite_Server.Options;
using ArchiveWebsite_Server.Repositories;
using ArchiveWebsite_Server.Services;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.AspNetCore;

namespace ArchiveWebsite_Server;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.Configure<FileStorageOptions>(
            builder.Configuration.GetSection("FileStorage")
            );
        builder.Services.Configure<ApiKeyOptions>(
            builder.Configuration.GetSection("ApiKey")
            );
        var connectionString = builder.Configuration.GetConnectionString("ArchiveDatabase");
        
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string is not found. Please check your configuration.");
        }
        // Add CORS
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy.WithOrigins("http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });
        
        builder.WebHost.ConfigureKestrel(o =>
        {
            o.Limits.MaxRequestBodySize = 2L * 1024 * 1024 * 1024;
        });

        // Add services to the container.
        builder.Services.AddScoped<ILoggers, Logger>();
        builder.Services.AddScoped<IFileHandler, FileHandler>();
        builder.Services.AddScoped(typeof(IArchiveRepository<>),typeof(ArchiveRepository<>));
        builder.Services.AddScoped<ISoftwareRepository, SoftwareRepository>();
        builder.Services.AddScoped<IVersionRepository, VersionRepository>();

        builder.Services.AddProblemDetails();

        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddDbContext<ArchiveDBContext>(
            options =>
            {
                options.UseSqlite(connectionString);
                options.UseSeeding((context, _) =>
                {
                    SeedData.Populate(context, true);
                });
            });

        builder.Services.Configure<FormOptions>(o =>
        {
            o.MultipartBodyLengthLimit = 2L * 1024 * 1024 * 1024;
        });

        builder.Services.AddMcpServer()
            .WithHttpTransport(options =>
            {
                options.SessionMode = HttpServerSessionMode.Stateless;
            })
            .WithToolsFromAssembly();
        
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseExceptionHandler();
        
        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseCors("AllowFrontend");

        app.UseApiKeyAuthentication();

        app.UseAuthorization();

        app.MapControllers();
        app.MapMcp("/mcp");

        app.Run();
    }
}