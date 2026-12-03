using Applications.DTOs.Section;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface ISectionService
{
    Task<OperationResult<IReadOnlyCollection<SectionResponse>>> GetListAsync();
    Task<OperationResult<SectionResponse>> GetByIdAsync(int id);
    Task<OperationResult<SectionResponse>> GetBySectionNumberAsync(string sectionNumber);
    Task<OperationResult<SectionResponse>> AddAsync(SectionRequest request);
    Task<OperationResult> UpdateAsync(int id, SectionRequest request);
    Task<OperationResult> DeleteAsync(int id);
    Task<OperationResult> DeleteAsync(string sectionNumber);
}