using CSM.Repository.Extensions;
using CSM.Service.Implementations;
using CSM.Service.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CSM.Service.Extensions;
public static class DependencyInjection
{
    public static void RegisterServices(this IServiceCollection services)
    {
        services.RegisterRepositories();
        //Registering Services
        services.AddScoped(typeof(IGenericService<,>), typeof(GenericService<,>));
        services.AddScoped<ICoverItemService, CoverItemService>();

    }
}
