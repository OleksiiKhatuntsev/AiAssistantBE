namespace Infrastructure.Repositories;

using Domain.Interfaces.Infrastructure.Repositories;
using Domain.Models.Models;

public class PromptItemRepository : IPromptItemRepository
{
    public async Task<IQueryable<PromptItemModel>> GetPromptItemsAsync(
        Guid promptId
    ) =>
        new List<PromptItemModel>
        {
            new()
            {
                PromptItemId = Guid.NewGuid(),
                PromptId = promptId,
                PromptIndexNumber = 0,
                PromptModel = new PromptModel
                {
                    PromptId = promptId,
                    Name = "Sample Prompt"
                },
                Template = "I need to cook {0}.\n",
                HasReplacement = true
            },
            new()
            {
                PromptItemId = Guid.NewGuid(),
                PromptId = promptId,
                PromptIndexNumber = 0,
                PromptModel = new PromptModel
                {
                    PromptId = promptId,
                    Name = "Sample Prompt"
                },
                Template =
                    "I have the following cooking items in kitchen - {0}.\n",
                HasReplacement = true
            },
            new()
            {
                PromptItemId = Guid.NewGuid(),
                PromptId = promptId,
                PromptIndexNumber = 0,
                PromptModel = new PromptModel
                {
                    PromptId = promptId,
                    Name = "Sample Prompt"
                },
                Template =
                    "You need to write a list of ingredients, and a short receipt",
                HasReplacement = false
            },
        }.AsQueryable();
}
