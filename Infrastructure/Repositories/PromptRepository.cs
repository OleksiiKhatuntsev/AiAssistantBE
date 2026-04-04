namespace Infrastructure.Repositories;

using Domain.Interfaces.Infrastructure.Repositories;
using Domain.Models.Models;

public class PromptRepository : IPromptRepository
{
    public Task<IQueryable<PromptModel>> GetPromptItemsAsync(Guid promptId)
    {
        return Task.FromResult(
            new List<PromptModel>
            {
                new()
                {
                    PromptId = promptId,
                    Name = "Sample Prompt"
                }
            }.AsQueryable());
    }
}
