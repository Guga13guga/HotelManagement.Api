using Google.GenAI;
using Google.GenAI.Interactions.Models.Interactions;
using HotelManagement.Api.Domain.Dtos;

namespace HotelManagement.Api.Domain.Services;

public class AiSevice
{
    private readonly Client _client;

    public AiSevice(Client client)
    {
        _client = client;
    }

    public async Task<AiResponse> GenerateResponseAsync(string prompt, string? systemPrompt, string? interactionId, bool? enableStreasming)
    {
        //var interaction = (await _client.Interactions.CreateAsync(new CreateModelInteraction
        //{
        //    Model = "gemini-3.5-flash-lite",
        //    SystemInstruction = systemPrompt,
        //    Input = InteractionsInput.CreateStr(prompt),
        //    PreviousInteractionId = interactionId,
        //    Stream = enableStreasming
        //})).Interaction!;

        var response = await _client.Interactions.CreateAsync(new CreateModelInteraction
        {
            Model = "gemini-helium",
            Input = InteractionsInput.CreateStr(prompt),
        });

        return new AiResponse
        {
            Message = response.Interaction?.OutputText?.ToString(),
            InteractionId = response.Interaction?.ContinuationIds?.FirstOrDefault()
        };
    }

}
