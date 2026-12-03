using Applications.DTOs.Course;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface ICourseService
{
    Task<OperationResult<IReadOnlyCollection<CourseResponse>>> GetListAsync();
    Task<OperationResult<CourseResponse>> GetByIdAsync(int id);
    Task<OperationResult<CourseResponse>> GetByCodeAsync(string code);
    Task<OperationResult<CourseResponse>> AddAsync(CourseRequest request);
    Task<OperationResult> UpdateAsync(int id, CourseRequest request);
    Task<OperationResult> DeactivateCourseAsync(int id);
    Task<OperationResult> DeleteAsync(int id);
}