using System.ComponentModel.DataAnnotations;

namespace SlotEase.Application.DTOs.Schedules;

public class CreateScheduleDto
{
    [Required(ErrorMessage = "Day of week is required.")]
    public DayOfWeek DayOfWeek { get; set; }

    [Required(ErrorMessage = "Start time is required.")]
    public TimeOnly StartTime { get; set; }

    [Required(ErrorMessage = "End time is required.")]
    public TimeOnly EndTime { get; set; }

    [Range(5, 120, ErrorMessage = "Slot minutes must be between 5 and 120.")]
    public int SlotMinutes { get; set; } = 15;
}