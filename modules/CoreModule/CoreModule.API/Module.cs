using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CoreModule.API.Controllers;
using CoreModule.Application.Contracts;
using CoreModule.Application.Extensions;
using CoreModule.Application.Services;
using CoreModule.Infrastructure.Extensions;
using Shared.Core.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CoreModule.Infrastructure.Extensions;
using CoreModule.Application.Extensions;

namespace CoreModule.Application;

public class Module : IModule
{
    public string Description => "The Core module api";
    public string Name => "Core Module api";
    public string NavigationLinkName => " ";
    public string URL => " ";

    public Type ModuleType => typeof(IData);

    public string StaticFilesPath => " ";

    public bool IsEnabled => true;


    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers().AddApplicationPart(typeof(EventTypeController).Assembly);
        services.AddInfrastructureCoreModuleServices(configuration);
        // services.AddCoreModuleApplicationServices();
    }
}