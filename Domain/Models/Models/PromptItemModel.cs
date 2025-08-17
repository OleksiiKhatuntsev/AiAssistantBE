namespace Domain.Models.Models;

public class PromptItemModel
{
    public Guid PromptItemId { get; set; }

    public int PromptIndexNumber { get; set;}

    public string Template { get; set; } = string.Empty;

    public bool HasReplacement { get; set; }

    public Guid PromptId { get; set; }

    public PromptModel PromptModel { get; set; }
}
