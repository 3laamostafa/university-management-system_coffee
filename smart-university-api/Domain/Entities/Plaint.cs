using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class Plaint : IEntity
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int GradeId { get; set; }
    public Grade Grade { get; set; } = null!;
    public string Reason { get; set; } = string.Empty;
    public PlaintStatus Status { get; set; } = PlaintStatus.Pending;
    public string? AdminResponse { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
