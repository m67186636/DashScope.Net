using DashScope.Models;
using DashScope.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DashScope
{
    internal class MainHostedService : BackgroundService
    {
        protected ILogger<MainHostedService> Logger { get; }
        protected IServiceProvider ServiceProvider { get; }

        public MainHostedService(ILogger<MainHostedService> logger,IServiceProvider serviceProvider)
        {
            Logger = logger;
            ServiceProvider = serviceProvider;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var list = new List<string>();
            while (true)
            {
                var chatRequest = new ChatRequest()
                {
                    Model = "qwen-plus",
                };
                //chatRequest.Model = "deepseek-v3.1";
                chatRequest.AddSystemMessage("You are a helpful assistant.");
                foreach (var item in list)
                    chatRequest.AddAssistantMessage(item);
                chatRequest.AddUserMessage(Console.ReadLine());
                var response = ServiceProvider.GetRequiredService<IChatService>().StreamChatAsync(chatRequest);
                await foreach (var item in response.WithCancellation(stoppingToken))
                {
                    Console.Write(item.Output.Choices.FirstOrDefault().Message.Content);
                }
                Console.WriteLine();
            }
        }
    }
}