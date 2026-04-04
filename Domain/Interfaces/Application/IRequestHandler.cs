namespace Domain.Interfaces.Application;

using AutoGen.Core;
using Infrastructure;
using Infrastructure.Repositories;
using Models.ViewModels;

public interface IRequestHandler
{
    public Task<IMessage> HandleRequestAsync(PromptPostViewModel prompt);
}
