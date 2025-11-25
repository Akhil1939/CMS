using CMS.Repository.Extensions;
using CMS.Service.DTOs.Dashboard;
using CMS.Service.Implementations;
using CMS.Service.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Service.Extensions;
public static class DependencyInjection
{
    public static void RegisterServices(this IServiceCollection services)
    {
        services.RegisterRepositories();
        //Registering Services
        services.AddScoped(typeof(IGenericService<,>), typeof(GenericService<,>));
        services.AddScoped<ICoverItemService, CoverItemService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IMenuService, MenuService>();
        services.AddScoped<IMenuItemService, MenuItemService>();
        services.AddScoped<IUserMenuService, UserMenuService>();
        services.AddScoped<IRatingService, RatingService>();
        services.AddScoped<IDashboardService, DahboardService>();
        services.AddScoped<ITableService, TableService>();
        services.AddScoped<IUserTableService, UserTableService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderItemService, OrderItemService>();
        services.AddScoped<ICustomerOrderService, CustomerOrderService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<ICookieService, CookieService>();
        services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
        services.AddScoped<IPdfService, PdfService>();
        services.AddTransient(typeof(Lazy<>), typeof(LazyService<>));
    }
}

public class LazyService<T> : Lazy<T>
{
    public LazyService(IServiceProvider provider)
        : base(() => provider.GetRequiredService<T>())
    {
    }
}