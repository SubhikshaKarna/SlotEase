namespace SlotEase.Application.DTOs.Schedules;

public class ScheduleDto
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public int SlotMinutes { get; set; }
}