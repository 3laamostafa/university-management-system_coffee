using Domain.Enums;

namespace Applications.DTOs.Plaint;

public record PlaintRequest
{
    public int StudentId { get; set; }
    public int GradeId { get; set; }
    public string Reason { get; set; } = string.Empty;
}