using Applications.DTOs.Plaint;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IPlaintService
{
    Task<OperationResult<PlaintResponse>> CreateAsync(PlaintRequest request);
    Task<OperationResult<IReadOnlyCollection<PlaintResponse>>> GetByStudentIdAsync(int studentId);
    Task<OperationResult> ReviewAsync(int id, PlaintReviewRequest request);
}