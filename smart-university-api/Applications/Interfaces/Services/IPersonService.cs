using Applications.DTOs.People;
using Applications.Shared;

namespace Applications.Interfaces.Services
{
    public interface IPersonService
    {
        Task<OperationResult<PersonResponse>> AddAsync(PersonRequest request);
        Task<OperationResult> DeleteAsync(int id);
        Task<OperationResult> DeleteAsync(string lastName);
        Task<OperationResult<PersonResponse>> GetByIdAsync(int id);
        Task<OperationResult<PersonResponse>> GetByNameAsync(string lastName);
        Task<OperationResult<IReadOnlyCollection<PersonResponse>>> GetListAsync();
        Task<OperationResult> UpdateAsync(int id, PersonRequest request);
    }
}
