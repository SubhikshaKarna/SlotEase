using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SlotEase.Application.DTOs.Doctors;
using SlotEase.Application.DTOs.Schedules;
using SlotEase.Application.Interfaces;

namespace SlotEase.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;
    private readonly IScheduleService _scheduleService;

    public DoctorsController(IDoctorService doctorService, IScheduleService scheduleService)
    {
        _doctorService = doctorService;
        _scheduleService = scheduleService;
    }

    [HttpGet]
    public async Task<ActionResult<List<DoctorDto>>> GetAll([FromQuery] int? departmentId)
    {
        var doctors = await _doctorService.GetAllAsync(departmentId);
        return Ok(doctors);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto)
    {
        var created = await _doctorService.CreateAsync(dto);
        return Created($"/api/doctors/{created.Id}", created);
    }

    [HttpGet("{doctorId}/schedules")]
    public async Task<ActionResult<List<ScheduleDto>>> GetSchedules(int doctorId)
    {
        return Ok(await _scheduleService.GetByDoctorAsync(doctorId));
    }

    [HttpPost("{doctorId}/schedules")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ScheduleDto>> CreateSchedule(int doctorId, CreateScheduleDto dto)
    {
        var created = await _scheduleService.CreateAsync(doctorId, dto);
        return Created($"/api/doctors/{doctorId}/schedules", created);
    }

    [HttpGet("{doctorId}/slots")]
    public async Task<ActionResult<List<SlotDto>>> GetSlots(int doctorId, [FromQuery] DateOnly date)
    {
        return Ok(await _scheduleService.GetSlotsAsync(doctorId, date));
    }
}