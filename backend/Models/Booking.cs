namespace backend.Models;

public class Booking
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ResourceId { get; set; }
    public string Status { get; set; } = "New";
    public int CreatedByUserId { get; set; } = 1;
    public int? AssigneeUserId { get; set; }
}