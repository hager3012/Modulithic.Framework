using CoreModule.Domain.Entities;
using Shared.Core.Repositories;

namespace CoreModule.Domain.Repositories.EventTypes;

/// <summary>
/// EventTypes Respositoy
/// </summary>
public interface IEventTypeRepository : IRepository<EventType, Guid>
{

}