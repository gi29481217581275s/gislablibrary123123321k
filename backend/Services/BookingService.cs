using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class BookingService : IBookingService
{
    private readonly object _lock = new();
    private readonly List<Booking> _items = new();
    private int _nextId = 1;
    private readonly ILogger<BookingService> _logger;

    private static readonly HashSet<string> AllowedStatuses = new()
    {
        "New", "InProgress", "Closed", "Cancelled"
    };

    public BookingService(ILogger<BookingService> logger)
    {
        _logger = logger;
    }

    public string Status => "In-memory REST (ЛР8)";

    public IReadOnlyList<Booking> GetAll()
    {
        lock (_lock)
        {
            return _items.ToList();
        }
    }

    public Booking? GetById(int id)
    {
        lock (_lock)
        {
            return _items.FirstOrDefault(b => b.Id == id);
        }
    }

    public ServiceResult<Booking> Create(CreateBookingRequest request)
    {
        var title = (request.Title ?? string.Empty).Trim();
        var description = (request.Description ?? string.Empty).Trim();
        var resourceId = request.ResourceId;

        if (title.Length < 5 || title.Length > 80)
            return ServiceResult<Booking>.Fail(ServiceError.BadRequest, "Проверьте поля: title 5–80 символов");

        if (resourceId <= 0)
            return ServiceResult<Booking>.Fail(ServiceError.BadRequest, "Проверьте поля: resourceId > 0");

        if (description.Length < 10 || description.Length > 500)
            return ServiceResult<Booking>.Fail(ServiceError.BadRequest, "Проверьте поля: description 10–500 символов");

        try
        {
            // Для проверки безопасного 500:
            // if (resourceId == 9999) throw new InvalidOperationException("Training failure");

            lock (_lock)
            {
                var id = _nextId++;
                var booking = new Booking
                {
                    Id = id,
                    Number = $"BR-{id:D4}",
                    Title = title,
                    Description = description,
                    ResourceId = resourceId,
                    Status = "New",
                    CreatedByUserId = 1,
                    AssigneeUserId = null
                };

                _items.Add(booking);
                return ServiceResult<Booking>.Ok(booking);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                "CreateBooking failed; resourceId={ResourceId}; error={ErrorType}",
                resourceId,
                ex.GetType().Name);
            throw;
        }
    }

    public ServiceResult<Booking> Assign(int id, int assigneeUserId)
    {
        if (assigneeUserId <= 0)
            return ServiceResult<Booking>.Fail(ServiceError.BadRequest, "assigneeUserId должен быть > 0");

        lock (_lock)
        {
            var booking = _items.FirstOrDefault(b => b.Id == id);
            if (booking is null)
                return ServiceResult<Booking>.Fail(ServiceError.NotFound, "Not found");

            booking.AssigneeUserId = assigneeUserId;
            return ServiceResult<Booking>.Ok(booking);
        }
    }

    public ServiceResult<Booking> ChangeStatus(int id, string? status)
    {
        if (string.IsNullOrWhiteSpace(status) || !AllowedStatuses.Contains(status))
            return ServiceResult<Booking>.Fail(ServiceError.BadRequest, "Недопустимый статус");

        lock (_lock)
        {
            var booking = _items.FirstOrDefault(b => b.Id == id);
            if (booking is null)
                return ServiceResult<Booking>.Fail(ServiceError.NotFound, "Not found");

            if (status == "InProgress" && booking.AssigneeUserId is null)
                return ServiceResult<Booking>.Fail(ServiceError.Conflict, "Invalid status transition: assignee required");

            booking.Status = status;
            return ServiceResult<Booking>.Ok(booking);
        }
    }
}