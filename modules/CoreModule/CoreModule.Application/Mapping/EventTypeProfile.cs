
using AutoMapper;
using CoreModule.Application.DTOs.EventType;
using CoreModule.Domain.Entities;

namespace CoreModule.Application.Mapping;
public class EventTypeProfile : Profile
{
    public EventTypeProfile()
    {
        CreateMap<CreateUpdateEventTypeDto, EventType>();

        CreateMap<EventType, EventTypeDto>();
    }
} 