namespace NelsProject.GraphQL.Types;

public record CreateProjectInput(
    string Name,
    string? Description,
    int MemberCount,
    double DiskUsage);

public record UpdateProjectInput(
    string? Name,
    string? Description,
    int? MemberCount,
    double? DiskUsage);

// Mutation payloads
public record CreateProjectSuccess(long Id);
public record DeleteProjectPayload(bool Deleted, long Id);

[UnionType("CreateProjectPayload")]
public abstract class CreateProjectPayload { }

public class CreateProjectSuccessPayload : CreateProjectPayload
{
    public long Id { get; set; }
}

public class CreateProjectErrorPayload : CreateProjectPayload
{
    public string Message { get; set; } = string.Empty;
}