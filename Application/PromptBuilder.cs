using Domain.Interfaces.Application;

namespace Application;

using Domain.Interfaces.Infrastructure.Repositories;
using Domain.Models.Models;
using Domain.Models.ViewModels;

public class PromptBuilder(IPromptItemRepository promptItemRepository)
    : IPromptBuilder
{
    public string BuildPrompt(
        string[] parameters,
        IEnumerable<PromptItemModel> promptItems)
    {
        var resultPrompt = string.Empty;

        for (int i = 0, j = 0; i < promptItems.Count(); i++)
        {
            var item = promptItems.ElementAt(i);
            if (item.HasReplacement)
            {
                item.Template = string.Format(
                    item.Template,
                    parameters[j]
                );
                j++;
            }

            resultPrompt += item.Template;
        }

        return resultPrompt;
    }
}
