using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class ExamSchedule : IEntity
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public int SemesterId { get; set; }
    public Semester Semester { get; set; } = null!;
    public DateTime ExamDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string CommitteePlace { get; set; } = string.Empty;
    public string SeatRange { get; set; } = string.Empty;
}
