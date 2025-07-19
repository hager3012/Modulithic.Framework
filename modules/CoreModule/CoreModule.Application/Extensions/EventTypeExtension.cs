using Microsoft.Extensions.DependencyInjection;
using CoreModule.Application.Contracts;
using CoreModule.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreModule.Application.Extensions;

public static class CoreModuleApplicationServiceCollections
{
    public static IServiceCollection AddSampleModuleApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IEventTypeAppService, EventTypeAppService>();

        return services;
    }
}