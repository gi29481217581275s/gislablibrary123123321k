using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _db;
    private readonly ILogger<BookingService> _logger;

    private static readonly HashSet<string> AllowedStatuses = new()
    {
        "New", "InProgress", "Closed", "Cancelled"
    };

    public BookingService(AppDbContext db, ILogger<BookingService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public string Status => "PostgreSQL + JWT auth (ЛР11)";

    public IReadOnlyList<Booking> GetAll()
    {
        return _db.Bookings.AsNoTracking().OrderBy(b => b.Id).ToList();
    }

    public Booking? GetById(int id)
    {
        return _db.Bookings.AsNoTracking().FirstOrDefault(b => b.Id == id);
    }

    public ServiceResult<Booking> Create(CreateBookingRequest request, int createdByUserId)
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

        if (!_db.Resources.Any(r => r.Id == resourceId))
            return ServiceResult<Booking>.Fail(ServiceError.BadRequest, "Ресурс с таким resourceId не найден");

        try
        {
            var tempNumber = "TMP-" + Guid.NewGuid().ToString("N")[..16];

            var booking = new Booking
            {
                Number = tempNumber,
                Title = title,
                Description = description,
                ResourceId = resourceId,
                Status = "New",
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = createdByUserId,
                AssigneeUserId = null
            };

            _db.Bookings.Add(booking);
            _db.SaveChanges();

            booking.Number = $"BR-{booking.Id:D4}";
            _db.SaveChanges();

            return ServiceResult<Booking>.Ok(booking);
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

        var booking = _db.Bookings.FirstOrDefault(b => b.Id == id);
        if (booking is null)
            return ServiceResult<Booking>.Fail(ServiceError.NotFound, "Not found");

        booking.AssigneeUserId = assigneeUserId;
        _db.SaveChanges();

        return ServiceResult<Booking>.Ok(booking);
    }

    public ServiceResult<Booking> ChangeStatus(int id, string? status, int userId, string role)
    {
        if (string.IsNullOrWhiteSpace(status) || !AllowedStatuses.Contains(status))
            return ServiceResult<Booking>.Fail(ServiceError.BadRequest, "Недопустимый статус");

        var booking = _db.Bookings.FirstOrDefault(b => b.Id == id);
        if (booking is null)
            return ServiceResult<Booking>.Fail(ServiceError.NotFound, "Not found");

        if (role == "Librarian")
        {
            if (booking.AssigneeUserId != userId)
                return ServiceResult<Booking>.Fail(ServiceError.Forbidden, "Можно менять статус только назначенной вам брони");

            if (status == "InProgress" && booking.AssigneeUserId is null)
                return ServiceResult<Booking>.Fail(ServiceError.Conflict, "Invalid status transition: assignee required");
        }
        else if (role == "Reader")
        {
            if (booking.CreatedByUserId != userId)
                return ServiceResult<Booking>.Fail(ServiceError.Forbidden, "Чужая бронь");

            if (!(booking.Status == "New" && status == "Cancelled"))
                return ServiceResult<Booking>.Fail(ServiceError.Conflict, "Читатель может только отменить свою новую бронь");
        }
        else
        {
            return ServiceResult<Booking>.Fail(ServiceError.Forbidden, "Недостаточно прав");
        }

        booking.Status = status;
        _db.SaveChanges();

        return ServiceResult<Booking>.Ok(booking);
    }
}