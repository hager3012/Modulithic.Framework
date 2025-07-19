using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CoreModule.Infrastructure.Presistence;
using CoreModule.Infrastructure.Presistence.Context;
using Shared.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreModule.Domain.Repositories.EventTypes;
using CoreModule.Infrastructure.Repositories.EventTypes;

namespace CoreModule.Infrastructure.Extensions;

public static class CoreModuleServiceCollections
{
    public static IServiceCollection AddInfrastructureCoreModuleServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CoreModuleDBContext>(options =>
      options.UseNpgsql(configuration.GetConnectionString("Default")));
        services.AddScoped<IBaseDbContext, CoreModuleDBContext>();
        services.AddScoped<IEventTypeRepository, EventTypeRepository>();
        services.AddScoped<IModuleDbMigrator, CoreModuleMigrator>();
        return services;
    }
}