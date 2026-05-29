using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

var apiKey = "Github_Pat_Token";
var model = "gpt-4o-mini";
var endpoint = "https://models.github.ai/inference";

IChatClient chatClient = new ChatClient(model,
                                        new ApiKeyCredential(apiKey),
                                        new OpenAIClientOptions { Endpoint = new Uri(endpoint) }).AsIChatClient();

AIAgent agent = new ChatClientAgent(chatClient,
                                    instructions: "You are a friendly assistant. Keep your answers brief.",
                                    name: "personalAgent");

Console.Write("Enter your text: ");
var userInput = Console.ReadLine() ?? string.Empty;

var result = agent.RunStreamingAsync(userInput);

await foreach (var update in result)
{
    Console.Write(update);
}
