using Applications.DTOs.Enrollment;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IEnrollmentService
{
    Task<OperationResult<IReadOnlyCollection<EnrollmentResponse>>> GetListAsync();
    Task<OperationResult<EnrollmentResponse>> GetByIdAsync(int id);
    Task<OperationResult<EnrollmentResponse>> GetByStudentIdAsync(int studentId);
    Task<OperationResult<EnrollmentResponse>> AddAsync(EnrollmentRequest request);
    Task<OperationResult> UpdateAsync(int id, EnrollmentRequest request);
    Task<OperationResult> DeleteAsync(int id);
}