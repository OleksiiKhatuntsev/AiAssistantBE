namespace Domain.Interfaces.Infrastructure.Repositories;

using Models.Models;

public interface IPromptItemRepository
{
    Task<IQueryable<PromptItemModel>> GetPromptItemsAsync(Guid promptId);
}
