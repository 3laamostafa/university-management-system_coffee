namespace Applications.DTOs.ExamSchedule;

public record ExamScheduleRequest
{
    public int CourseId { get; set; }
    public int SemesterId { get; set; }
    public DateTime ExamDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string CommitteePlace { get; set; } = string.Empty;
    public string SeatRange { get; set; } = string.Empty;
}