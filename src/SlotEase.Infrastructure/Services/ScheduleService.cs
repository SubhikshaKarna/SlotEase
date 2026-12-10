using Microsoft.EntityFrameworkCore;
using SlotEase.Application.DTOs.Schedules;
using SlotEase.Application.Exceptions;
using SlotEase.Application.Interfaces;
using SlotEase.Domain.Entities;
using SlotEase.Infrastructure.Persistence;

namespace SlotEase.Infrastructure.Services;

public class ScheduleService : IScheduleService
{
    private readonly AppDbContext _db;

    public ScheduleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ScheduleDto>> GetByDoctorAsync(int doctorId)
    {
        await EnsureDoctorExists(doctorId);

        var schedules = await _db.DoctorSchedules
            .AsNoTracking()
            .Where(s => s.DoctorId == doctorId)
            .OrderBy(s => s.DayOfWeek)
            .ThenBy(s => s.StartTime)
            .ToListAsync();

        return schedules.Select(ToDto).ToList();
    }

    public async Task<ScheduleDto> CreateAsync(int doctorId, CreateScheduleDto dto)
    {
        await EnsureDoctorExists(doctorId);

        if (dto.StartTime >= dto.EndTime)
        {
            throw new BadRequestException("Start time must be before end time.");
        }

        var length = (dto.EndTime - dto.StartTime).TotalMinutes;
        if (length < dto.SlotMinutes)
        {
            throw new BadRequestException("The time block is shorter than one slot.");
        }

        var overlaps = await _db.DoctorSchedules.AnyAsync(s =>
            s.DoctorId == doctorId &&
            s.DayOfWeek == dto.DayOfWeek &&
            s.StartTime < dto.EndTime &&
            dto.StartTime < s.EndTime);

        if (overlaps)
        {
            throw new ConflictException("This time block overlaps an existing schedule for that day.");
        }

        var schedule = new DoctorSchedule
        {
            DoctorId = doctorId,
            DayOfWeek = dto.DayOfWeek,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            SlotMinutes = dto.SlotMinutes
        };

        _db.DoctorSchedules.Add(schedule);
        await _db.SaveChangesAsync();

        return ToDto(schedule);
    }

    private async Task EnsureDoctorExists(int doctorId)
    {
        var exists = await _db.Doctors.AnyAsync(d => d.Id == doctorId);
        if (!exists)
        {
            throw new NotFoundException($"Doctor with id {doctorId} was not found.");
        }
    }

    private static ScheduleDto ToDto(DoctorSchedule s) => new()
    {
        Id = s.Id,
        DoctorId = s.DoctorId,
        DayOfWeek = s.DayOfWeek.ToString(),
        StartTime = s.StartTime.ToString("HH:mm"),
        EndTime = s.EndTime.ToString("HH:mm"),
        SlotMinutes = s.SlotMinutes
    };
}