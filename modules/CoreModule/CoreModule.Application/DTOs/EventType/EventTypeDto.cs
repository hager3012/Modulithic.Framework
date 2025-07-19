namespace CoreModule.Application.DTOs.EventType;

/// <summary>
/// Sample View Dto.
/// </summary>
public class EventTypeDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }

}