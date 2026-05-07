using NelsProject.Data;
using NelsProject.GraphQL.Types;
using NelsProject.Models;

namespace NelsProject.GraphQL.Mutations;

public class ProjectMutations
{
    public async Task<CreateProjectSuccessPayload> CreateProject(
        CreateProjectInput input,
        AppDbContext db,
        CancellationToken ct)
    {
        var project = new Project
        {
            Name        = input.Name,
            Description = input.Description,
            MemberCount = input.MemberCount,
            DiskUsage   = input.DiskUsage
        };
        db.Projects.Add(project);
        await db.SaveChangesAsync(ct);
        return new CreateProjectSuccessPayload { Id = project.Id };
    }

    public async Task<Project?> UpdateProject(
        long id, UpdateProjectInput input, AppDbContext db, CancellationToken ct)
    {
        var project = await db.Projects.FindAsync([id], ct);
        if (project is null) return null;

        if (input.Name is not null)        project.Name        = input.Name;
        if (input.Description is not null) project.Description = input.Description;
        if (input.MemberCount is not null) project.MemberCount = input.MemberCount.Value;
        if (input.DiskUsage is not null)   project.DiskUsage   = input.DiskUsage.Value;

        await db.SaveChangesAsync(ct);
        return project;
    }

    public async Task<DeleteProjectPayload> DeleteProject(
        long id, AppDbContext db, CancellationToken ct)
    {
        var project = await db.Projects.FindAsync([id], ct);
        if (project is null) return new DeleteProjectPayload(false, id);

        db.Projects.Remove(project);
        await db.SaveChangesAsync(ct);
        return new DeleteProjectPayload(true, id);
    }
}