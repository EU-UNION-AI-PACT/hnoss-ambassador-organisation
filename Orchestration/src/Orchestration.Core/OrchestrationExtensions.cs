using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Orchestration.Core.Interfaces;
using Orchestration.Core.Services;

namespace Orchestration.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOrchestration(this IServiceCollection services)
    {
        services.AddSingleton<IWorkflowRepository, InMemoryWorkflowRepository>();
        services.AddSingleton<IWorkflowValidator, WorkflowValidator>();
        services.AddScoped<IStepExecutor, StepExecutor>();
        services.AddScoped<IOrchestrationEngine, OrchestrationEngine>();
        
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        return services;
    }
}

public class OrchestrationHostedService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OrchestrationHostedService> _logger;

    public OrchestrationHostedService(IServiceProvider serviceProvider, ILogger<OrchestrationHostedService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Orchestration service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IWorkflowRepository>();
                var engine = scope.ServiceProvider.GetRequiredService<IOrchestrationEngine>();

                var activeWorkflows = await repository.GetActiveWorkflowsAsync();
                _logger.LogDebug("Checking {Count} active workflows", activeWorkflows.Count());

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in orchestration service");
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }

        _logger.LogInformation("Orchestration service stopped");
    }
}