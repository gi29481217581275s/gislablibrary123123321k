using System.Security.Claims;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _service;

    public BookingsController(IBookingService service)
    {
        _service = service;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
    private string CurrentRole => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            service = _service.Status,
            note = "REST + JWT auth (ЛР11)"
        });
    }

    [HttpGet]
    public ActionResult<IEnumerable<BookingResponse>> GetAll()
    {
        var list = _service.GetAll().Select(BookingResponse.FromModel);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public ActionResult<BookingResponse> GetById(int id)
    {
        var booking = _service.GetById(id);
        if (booking is null)
            return NotFound(new { error = "Not found" });

        return Ok(BookingResponse.FromModel(booking));
    }

    [HttpPost]
    [Authorize(Roles = "Reader")]
    public ActionResult<BookingResponse> Create([FromBody] CreateBookingRequest request)
    {
        var result = _service.Create(request, CurrentUserId);
        if (!result.IsSuccess)
            return MapError(result);

        var response = BookingResponse.FromModel(result.Value!);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = "Librarian")]
    public ActionResult<BookingResponse> Assign(int id, [FromBody] AssignBookingRequest request)
    {
        var result = _service.Assign(id, request.AssigneeUserId);
        if (!result.IsSuccess)
            return MapError(result);

        return Ok(BookingResponse.FromModel(result.Value!));
    }

    [HttpPatch("{id:int}/status")]
    public ActionResult<BookingResponse> ChangeStatus(int id, [FromBody] ChangeStatusRequest request)
    {
        var result = _service.ChangeStatus(id, request.Status, CurrentUserId, CurrentRole);
        if (!result.IsSuccess)
            return MapError(result);

        return Ok(BookingResponse.FromModel(result.Value!));
    }

    private ActionResult MapError<T>(ServiceResult<T> result)
    {
        var body = new { error = result.ErrorMessage ?? "Error" };
        return result.Error switch
        {
            ServiceError.BadRequest => BadRequest(body),
            ServiceError.NotFound => NotFound(body),
            ServiceError.Conflict => Conflict(body),
            ServiceError.Forbidden => StatusCode(StatusCodes.Status403Forbidden, body),
            _ => BadRequest(body)
        };
    }
}