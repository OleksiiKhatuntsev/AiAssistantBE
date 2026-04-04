namespace Domain.Models.ViewModels;

public class PromptPostViewModel
{
    public Guid PromptId { get; set; }

    public string Parameters { get; set; } = string.Empty;
}
