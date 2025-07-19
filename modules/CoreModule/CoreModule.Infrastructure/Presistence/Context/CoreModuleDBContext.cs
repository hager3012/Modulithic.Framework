using Microsoft.EntityFrameworkCore;
using CoreModule.Domain.Entities;
using Shared.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreModule.Infrastructure.Presistence.Context;

public class CoreModuleDBContext : BaseDbContext
{
    public CoreModuleDBContext(DbContextOptions<CoreModuleDBContext> options) : base(options)
    {
    }

    #region DbSets
    public DbSet<EventType> EventTypes { get; set; }
    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CoreModuleDBContext).Assembly);
    }
}