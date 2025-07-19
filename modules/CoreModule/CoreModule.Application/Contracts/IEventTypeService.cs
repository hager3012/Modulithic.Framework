using CoreModule.Application.DTOs.EventType;
using Shared.Application.SharedConractsApplication;
using Shared.Core.DependencyInjections;
using Shared.Core.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CoreModule.Application.Contracts;

/// <summary>
/// Contract for event type entity.
/// </summary>
public interface IEventTypeAppService : ICrudAppService<CreateUpdateEventTypeDto, Result<EventTypeDto>, Guid, Result<List<EventTypeDto>>>, IApplicationService, IScopedService
{

}