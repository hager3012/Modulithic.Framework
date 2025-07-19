using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using CoreModule.Infrastructure.Presistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreModule.Infrastructure.Presistence;

public class CoreModuleDbContextFactory : IDesignTimeDbContextFactory<CoreModuleDBContext>
{

    CoreModuleDBContext IDesignTimeDbContextFactory<CoreModuleDBContext>.CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<CoreModuleDBContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=LMSLocal;Username=postgres;Password=admin1234;Include Error Detail=true");

        return new CoreModuleDBContext(optionsBuilder.Options);
    }
}