using Orchestration.Core.Models;

namespace Orchestration.Core.Interfaces;

public interface IWorkflowStep
{
    string Name { get; }
    Task<Dictionary<string, object>> ExecuteAsync(OrchestrationContext context, Dictionary<string, object> parameters);
}

public interface IOrchestrationEngine
{
    Task<WorkflowDefinition> ExecuteWorkflowAsync(WorkflowDefinition workflow, CancellationToken cancellationToken = default);
    Task<WorkflowDefinition> GetWorkflowStatusAsync(string workflowId);
    Task CancelWorkflowAsync(string workflowId);
}

public interface IWorkflowRepository
{
    Task<WorkflowDefinition?> GetWorkflowAsync(string id);
    Task SaveWorkflowAsync(WorkflowDefinition workflow);
    Task UpdateWorkflowStatusAsync(string id, WorkflowStatus status);
    Task<IEnumerable<WorkflowDefinition>> GetActiveWorkflowsAsync();
}

public interface IStepExecutor
{
    Task<Dictionary<string, object>> ExecuteStepAsync(WorkflowStep step, OrchestrationContext context);
}

public interface IWorkflowValidator
{
    Task<(bool IsValid, List<string> Errors)> ValidateWorkflowAsync(WorkflowDefinition workflow);
}