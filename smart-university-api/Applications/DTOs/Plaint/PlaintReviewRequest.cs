using Domain.Enums;

namespace Applications.DTOs.Plaint;

public record PlaintReviewRequest
{
    public PlaintStatus Status { get; set; }
    public string AdminResponse { get; set; } = string.Empty;
}