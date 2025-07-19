
using AutoMapper;
using CoreModule.Application.Contracts;
using CoreModule.Application.DTOs.EventType;
using CoreModule.Domain.Entities;
using CoreModule.Domain.Repositories.EventTypes;
using Shared.Core.Results;

namespace CoreModule.Application.Services;

public class EventTypeAppService : IEventTypeAppService
{
    private readonly IMapper _mapper;
    private readonly IEventTypeRepository _eventTypeRepository;

    public EventTypeAppService(IMapper mapper, IEventTypeRepository eventTypeRepository)
    {
        _mapper = mapper;
        _eventTypeRepository = eventTypeRepository;
    }
    #region Public Methods
    ///<inheritdoc />
    public async Task<Result<EventTypeDto>> CreateAsync(CreateUpdateEventTypeDto input)
    {
        var eventType = _mapper.Map<EventType>(input);
        var isAdded = await _eventTypeRepository.AddAsync(eventType);

        if (!isAdded)
        {
            return Result.Error("Event Type could not be added");
        }
        return Result.Success(_mapper.Map<EventTypeDto>(eventType));
    }

    ///<inheritdoc />
    public async Task<Result<EventTypeDto>> DeleteAsync(Guid id)
    {
        var eventType = await _eventTypeRepository.GetByIdAsync(id);

        if (eventType == null)
        {
            return Result.Error("Event Type not found");
        }

        var isDeleted = await _eventTypeRepository.DeleteAsync(eventType);

        if (!isDeleted)
        {
            return Result.Error("Event Type could not be deleted");
        }

        return Result.Success(_mapper.Map<EventTypeDto>(eventType));
    }

    ///<inheritdoc />
    public async Task<Result<List<EventTypeDto>>> GetAllAsync()
    {
        var eventTypes = await _eventTypeRepository.GetAllAsync();
        return Result.Success(_mapper.Map<List<EventTypeDto>>(eventTypes));
    }

    ///<inheritdoc />
    public async Task<Result<EventTypeDto>> GetByIdAsync(Guid id)
    {
        var eventType = await _eventTypeRepository.GetByIdAsync(id);

        if (eventType == null)
        {
            return Result.Error("Event Type not found");
        }
        return Result.Success(_mapper.Map<EventTypeDto>(eventType));
    }

    ///<inheritdoc />
    public async Task<Result<EventTypeDto>> UpdateAsync(CreateUpdateEventTypeDto input, Guid id)
    {
        var _eventType = await _eventTypeRepository.GetByIdAsync(id);

        if (_eventType == null)
        {
            return Result.Error("Event Type not found");
        }
        _mapper.Map(input, _eventType);

        var isUpdated = await _eventTypeRepository.EditAsync(_eventType);

        if (!isUpdated)
        {
            return Result.Error("Event Type could not be updated");
        }

        return Result.Success(_mapper.Map<EventTypeDto>(_eventType));
    }
    #endregion
}