using Applications.DTOs.Grade;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IGradeService
{
    Task<OperationResult<IReadOnlyCollection<GradeResponse>>> GetListAsync();
    Task<OperationResult<GradeResponse>> GetByIdAsync(int id);
    Task<OperationResult<IReadOnlyCollection<GradeResponse>>> GetByStudentIdAsync(int studentId);
    Task<OperationResult<IReadOnlyCollection<GradeResponse>>> GetByCourseIdAsync(int courseId);
    Task<OperationResult<GradeResponse>> AddAsync(GradeRequest request);
    Task<OperationResult> UpdateAsync(int id, GradeRequest request);
    Task<OperationResult> DeleteAsync(int id);
}