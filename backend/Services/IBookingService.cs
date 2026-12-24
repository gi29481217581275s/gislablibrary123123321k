using backend.Dtos;
using backend.Models;

namespace backend.Services;

public enum ServiceError
{
    None,
    BadRequest,
    NotFound,
    Conflict,
    Forbidden
}

public class ServiceResult<T>
{
    public bool IsSuccess { get; init; }
    public T? Value { get; init; }
    public ServiceError Error { get; init; }
    public string? ErrorMessage { get; init; }

    public static ServiceResult<T> Ok(T value) => new() { IsSuccess = true, Value = value };
    public static ServiceResult<T> Fail(ServiceError error, string message) =>
        new() { IsSuccess = false, Error = error, ErrorMessage = message };
}

public interface IBookingService
{
    string Status { get; }

    IReadOnlyList<Booking> GetAll();
    Booking? GetById(int id);

    ServiceResult<Booking> Create(CreateBookingRequest request, int createdByUserId);
    ServiceResult<Booking> Assign(int id, int assigneeUserId);
    ServiceResult<Booking> ChangeStatus(int id, string? status, int userId, string role);
}