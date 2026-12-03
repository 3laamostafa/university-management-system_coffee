using Applications.DTOs.DocsVerification;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IDocsVerificationService
{
    Task<OperationResult<IReadOnlyCollection<DocsVerificationResponse>>> GetListAsync();
    Task<OperationResult<DocsVerificationResponse>> GetByIdAsync(int id);
    Task<OperationResult<DocsVerificationResponse>> GetByPersonIdAsync(int personId);
    Task<OperationResult<DocsVerificationResponse>> CreateAsync(DocsVerificationRequest request);
    Task<OperationResult> UpdateAsync(int id, DocsVerificationRequest request);
    Task<OperationResult> VerifyDocumentAsync(int id, VerifyDocumentRequest request);
    Task<OperationResult> DeleteAsync(int id);
}