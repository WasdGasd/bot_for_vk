using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VKBot.Web.Services;
using VKBot.Web.Models;
using VKBot.Web.Data;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Configuration
builder.Services.Configure<VkSettings>(builder.Configuration.GetSection("VkSettings"));

// Add services
builder.Services.AddControllers();

builder.Services.AddHttpClient();


// DB context
var connectionString = builder.Configuration.GetValue<string>("ConnectionStrings:Default") ?? "Data Source=bot.db";
builder.Services.AddDbContext<BotDbContext>(opts => opts.UseSqlite(connectionString));

// Application services
builder.Services.AddScoped<CommandService>();
builder.Services.AddScoped<LogService>();
builder.Services.AddScoped<StatisticsService>();
builder.Services.AddSingleton<ErrorLogger>();
builder.Services.AddHostedService<BotService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure DB created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BotDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();
app.UseCors("AllowLocalhost");

// Simple middleware to protect API with an optional admin key (set ADMIN_KEY env var or in config)
var adminKey = app.Configuration["AdminKey"];
app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path.StartsWithSegments("/api"))
    {
        if (!string.IsNullOrEmpty(adminKey))
        {
            var header = ctx.Request.Headers["x-admin-key"].ToString();
            if (string.IsNullOrEmpty(header) || header != adminKey)
            {
                ctx.Response.StatusCode = 401;
                await ctx.Response.WriteAsync("Unauthorized");
                return;
            }
        }
    }
    await next();
});

app.UseAuthorization();
app.MapControllers();
app.Run();
