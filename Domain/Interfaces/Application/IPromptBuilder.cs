using Domain.Models.ViewModels;

namespace Domain.Interfaces.Application
{
    using Models.Models;

    public interface IPromptBuilder
    {
        string BuildPrompt(
            string[] parameters,
            IEnumerable<PromptItemModel> promptItems);
    }
}