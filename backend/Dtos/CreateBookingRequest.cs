namespace backend.Dtos;

public class CreateBookingRequest
{
    public string? Title { get; set; }
    public int ResourceId { get; set; }
    public string? Description { get; set; }
}