using CSM.Common.Constants;
using CSM.Repository.Contexts;
using CSM.Repository.Implementations;
using CSM.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CSM.Repository.Extensions;
public static class DependencyInjection
{
    public static void RegisterDBContext(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(config.GetConnectionString(Constant.AppDbConnection));
        });
    }

    public static void RegisterRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<ICoverItemRepository, CoverItemRepository>();
    }
}
