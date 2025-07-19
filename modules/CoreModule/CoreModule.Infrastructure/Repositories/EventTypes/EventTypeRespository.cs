using Shared.Infrastructure.Persistence;
using Shared.Infrastructure.Repositories;
using CoreModule.Domain.Entities;
using CoreModule.Domain.Repositories.EventTypes;

namespace CoreModule.Infrastructure.Repositories.EventTypes;

public class EventTypeRepository : Repository<EventType, Guid>, IEventTypeRepository
{
    public EventTypeRepository(IBaseDbContext context) : base(context)
    {
    }
}