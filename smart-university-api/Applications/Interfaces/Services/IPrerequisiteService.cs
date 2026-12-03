using Applications.DTOs.Prerequisite;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IPrerequisiteService
{
    Task<OperationResult<IReadOnlyCollection<PrerequisiteResponse>>> GetByCourseIdAsync(int courseId);
    Task<OperationResult<PrerequisiteResponse>> GetByIdAsync(int id);
    Task<OperationResult<PrerequisiteResponse>> AddAsync(PrerequisiteRequest request);
    Task<OperationResult> UpdateAsync(int id, PrerequisiteRequest request);
    Task<OperationResult> DeleteAsync(int id);
    Task<OperationResult> DeleteForCourseAsync(int courseId);
}