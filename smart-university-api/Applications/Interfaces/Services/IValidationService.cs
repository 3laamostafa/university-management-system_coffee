using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IValidationService
{
    Task<OperationResult> ValidateAsync<T>(T model);
    OperationResult Validate<T>(T model);
}