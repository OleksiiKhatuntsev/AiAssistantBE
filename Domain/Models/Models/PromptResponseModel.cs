namespace Domain.Models.Models;

public class PromptResponseModel
{
    public Guid PromptResponseId { get; set; }

    public string ResponseText { get; set; } = string.Empty;

    public Guid PromptId { get; set; }

    public PromptModel PromptModel { get; set; }
}
