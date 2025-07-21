using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CoreModule.Application.Extensions;
using CoreModule.Infrastructure.Extensions;
using Shared.Core.Contracts;
using CoreModule.Ui.Nav;
using Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CoreModule.Infrastructure.Extensions;
using CoreModule.Application.Extensions;

namespace CoreModule.Ui;

public class Module : IModule
{
    public string Description => "The first module";
    public string Name => "Core Module Ui";
    public string NavigationLinkName => "Core Module Ui";
    public string URL => "Component/razor";

    public Type ModuleType => typeof(IUiModule);

    public string StaticFilesPath => "Product.Module.Ui/wwwroot";

    public bool IsEnabled => true;

    
    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<INavigationProvider, EventTypeNavigationProvider>();
        services.AddInfrastructureCoreModuleServices(configuration);
        services.AddCoreModuleApplicationServices();

    }
}