using Shared.Infrastructure.Entities;

namespace CoreModule.Domain.Entities;

public class EventType: Auditable<Guid>
{
    public required string Name { get; set; }
    public string? Description { get; set; }
}
