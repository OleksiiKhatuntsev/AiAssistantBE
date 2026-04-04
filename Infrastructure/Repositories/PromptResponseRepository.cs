namespace Infrastructure.Repositories;

using Domain.Interfaces.Infrastructure.Repositories;
using Domain.Models.Models;

public class PromptResponseRepository : IPromptResponseRepository
{
    public async Task<PromptResponseModel> GetPromptResponseAsync(
        Guid promptId
    ) =>
        new PromptResponseModel{
                PromptId = promptId,
                ResponseText = "Write response via the following template:\n" +
                               "Ingredients: <ingredientsForDish>\n" +
                               "Instructions: <instructionsForDish>\n" +
                               "Tips: <tipsForDish>",
        };
}
