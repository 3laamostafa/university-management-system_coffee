using Applications.DTOs;
using Applications.Shared;

namespace Applications.Interfaces.Services
{
    public interface ICountryService
    {
        Task<OperationResult<CountryResponse>> GetByCodeAsync(string code);
        Task<OperationResult<CountryResponse>> GetByIdAsync(int id);
        Task<OperationResult<CountryResponse>> GetByNameAsync(string name);
        Task<OperationResult<IReadOnlyCollection<CountryResponse>>> GetListAsync();
    }
}