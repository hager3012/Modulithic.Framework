

using CoreModule.Application.DTOs.EventType;
using Shared.Application.SharedConractsApplication;
using Shared.Core.DependencyInjections;
using Shared.Core.Results;

namespace CoreModule.Application.Contracts;

/// <summary>
/// Contract for event type entity.
/// </summary>
public interface IEventTypeAppService : ICrudAppService<CreateUpdateEventTypeDto, Result<EventTypeDto>, Guid, Result<List<EventTypeDto>>>, IApplicationService, IScopedService
{

}