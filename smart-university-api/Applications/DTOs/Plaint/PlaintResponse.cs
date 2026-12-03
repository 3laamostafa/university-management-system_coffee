using Domain.Enums;

namespace Applications.DTOs.Plaint;

public record PlaintResponse
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int GradeId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public PlaintStatus Status { get; set; }
    public string? AdminResponse { get; set; }
    public DateTime CreatedAt { get; set; }
}