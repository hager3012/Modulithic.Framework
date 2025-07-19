using AutoMapper;
using Shared.Application.Mapping;

namespace CoreModule.Application.Mapping;

public class EventTypeAutoMapperProfileProvider : IHasAutoMapperProfiles
{
    public IEnumerable<Profile> GetProfiles()
    {
        return new Profile[] {
            new EventTypeProfile()
    };
    }
}