using backend.Models;

namespace backend.Dtos;

public class BookingResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int ResourceId { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }

    public static BookingResponse FromModel(Booking b) => new()
    {
        Id = b.Id,
        Number = b.Number,
        Title = b.Title,
        Description = b.Description,
        Status = b.Status,
        ResourceId = b.ResourceId,
        CreatedByUserId = b.CreatedByUserId,
        AssigneeUserId = b.AssigneeUserId
    };
}