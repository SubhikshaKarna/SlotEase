using SlotEase.Application.DTOs.Schedules;

namespace SlotEase.Application.Interfaces;

public interface IScheduleService
{
    Task<List<ScheduleDto>> GetByDoctorAsync(int doctorId);
    Task<ScheduleDto> CreateAsync(int doctorId, CreateScheduleDto dto);
    Task<List<SlotDto>> GetSlotsAsync(int doctorId, DateOnly date);
}