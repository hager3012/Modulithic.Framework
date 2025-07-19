namespace CoreModule.Application.DTOs.EventType;

/// <summary>
/// EventTyp Create Update Dto.
/// </summary>
public class CreateUpdateEventTypeDto
{
    public required string Name { get; set; }
    public string? Description { get; set; }

}