using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class Student : IEntity
{
    public int Id { get; set; }
    public required string StudentNumber { get; set; }
    public StudentStatus StudentStatus { get; set; }
    public string? Notes { get; set; }

    public decimal CGPA { get; set; } = 0.00m;
    public DegreeType DegreeType { get; set; } = DegreeType.Bachelor;
    public string? MilitaryStatus { get; set; }

    public int PersonId { get; set; }
    public required Person Person { get; set; }
}