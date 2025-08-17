namespace Domain.Interfaces.Infrastructure.Repositories;

using Models.Models;

public interface IPromptResponseRepository
{
    Task<PromptResponseModel> GetPromptResponseAsync(Guid promptId);
}
