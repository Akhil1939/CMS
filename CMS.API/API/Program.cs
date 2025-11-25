using System.Runtime.InteropServices;
using CMS.API.Extentions;
using CMS.API.Middlewares;
using CMS.Repository.Extensions;
using CMS.Service.Extensions;
using Microsoft.AspNetCore.Mvc;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

var wkhtmlPath = Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox.dll");
NativeLibrary.Load(wkhtmlPath);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.Configure<ApiBehaviorOptions>(options => options.SuppressModelStateInvalidFilter = true);

builder.Services.RegisterDBContext(builder.Configuration);

builder.Services.RegisterServices();

builder.Services.AddHttpContextAccessor();

builder.Services.AddSwaggerGen();

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

WebApplication app = builder.Build();
app.MigrateDatabase();
app.UseMiddleware<ExceptionMiddleware>();

app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
