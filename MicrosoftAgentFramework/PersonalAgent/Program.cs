using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.ComponentModel;

// Github AI credentials
var apiKey = "Github_Pat_Token";
var model = "gpt-4o-mini";
var endpoint = "https://models.github.ai/inference";

// Setting up connection with model
IChatClient chatClient = new ChatClient(model,
                                        new ApiKeyCredential(apiKey),
                                        new OpenAIClientOptions { Endpoint = new Uri(endpoint) }).AsIChatClient();

// Create agent for personal assistant
// Add tools to be used by it
AIAgent agent = new ChatClientAgent(chatClient,
                                    instructions: "You are a friendly assistant. Keep your answers brief.",
                                    name: "personalAgent",
                                    tools: [AIFunctionFactory.Create(GetWeather)]);

// Creating a session to maintain conversation history
AgentSession session = await agent.CreateSessionAsync();

while (true)
{
    Console.Write("Enter your text: ");
    var userInput = Console.ReadLine() ?? string.Empty;

    if (string.IsNullOrEmpty(userInput)) break;

    var result = agent.RunStreamingAsync(userInput, session);

    await foreach (var update in result)
    {
        Console.Write(update);
    }
    Console.WriteLine();
}

// Adding tool
[Description("Get the weather for a given location.")]
static string GetWeather([Description("The location to get the weather for.")] string location)
    => $"The weather in {location} is cloudy with a high of 15°C.";