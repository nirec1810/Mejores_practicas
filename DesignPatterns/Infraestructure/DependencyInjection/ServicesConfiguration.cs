using DesignPatterns.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DesignPatterns.Infraestructure.DependencyInjection
{
    public class ServicesConfiguration
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Usar DBVehicleRepository al integrar Base de datos
            //services.AddTransient<IVehicleRepository, DBVehicleRepository>();
            // Mientras BD no esta lista:
            services.AddTransient<IVehicleRepository, MyVehiclesRepository>();
        }
    }
}
