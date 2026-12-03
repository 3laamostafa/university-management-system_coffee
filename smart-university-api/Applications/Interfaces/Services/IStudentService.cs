using Applications.DTOs.Student;
using Applications.Shared;
using Domain.Enums;

namespace Applications.Interfaces.Services
{
    public interface IStudentService
    {
        Task<OperationResult<IReadOnlyCollection<StudentResponse>>> GetListAsync();
        Task<OperationResult<StudentResponse>> GetByIdAsync(int id);
        Task<OperationResult<StudentResponse>> GetByStudentNumberAsync(string studentNumber);
        Task<OperationResult> DeleteAsync(int id);
        Task<OperationResult> DeleteAsync(string studentNumber);
        Task<OperationResult<StudentResponse>> AddAsync(StudentRequest request);
        Task<OperationResult> UpdateAsync(int id, StudentRequest request);
        Task<OperationResult> UpdateStudentStatusAsync(int id, UpdateStudentStatusRequest request);
    }
}
