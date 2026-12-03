namespace Applications.DTOs.ExamSchedule;

public record ExamScheduleResponse
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int SemesterId { get; set; }
    public string SemesterTermCode { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string CommitteePlace { get; set; } = string.Empty;
    public string SeatRange { get; set; } = string.Empty;
}