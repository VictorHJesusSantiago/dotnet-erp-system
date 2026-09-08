using MediatR;

namespace ERP.Application.Features.CRM.Pipeline.Commands;

public record CreatePipelineCommand(
    string Name,
    string? Description,
    bool IsDefault,
    List<PipelineStageCommand> Stages
) : IRequest<Guid>;

public record UpdatePipelineCommand(
    Guid Id,
    string Name,
    string? Description,
    bool IsDefault,
    List<PipelineStageCommand> Stages
) : IRequest<Unit>;

public record DeletePipelineCommand(Guid Id) : IRequest<Unit>;

public record AddPipelineStageCommand(
    Guid PipelineId,
    string Name,
    int Order,
    int Probability,
    string? Color
) : IRequest<Guid>;

public record UpdatePipelineStageCommand(
    Guid StageId,
    string Name,
    int Order,
    int Probability,
    string? Color
) : IRequest<Unit>;

public record DeletePipelineStageCommand(Guid StageId) : IRequest<Unit>;

public record ReorderPipelineStagesCommand(
    Guid PipelineId,
    List<StageOrderCommand> Stages
) : IRequest<Unit>;

public class PipelineStageCommand
{
    public string Name { get; set; } = string.Empty;
    public int Order { get; set; }
    public int Probability { get; set; }
    public string? Color { get; set; }
}

public class StageOrderCommand
{
    public Guid StageId { get; set; }
    public int NewOrder { get; set; }
}
