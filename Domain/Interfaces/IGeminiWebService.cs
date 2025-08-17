namespace Domain.Interfaces;

using AutoGen.Core;

public interface IGeminiWebService
{
    Task<IMessage> MakeRequest();
}