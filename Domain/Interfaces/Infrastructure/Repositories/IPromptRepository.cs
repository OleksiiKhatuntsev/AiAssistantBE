namespace Domain.Interfaces.Infrastructure.Repositories;

using Models.Models;

public interface IPromptRepository
{
    Task<IQueryable<PromptModel>> GetPromptItemsAsync(Guid promptId);
}
