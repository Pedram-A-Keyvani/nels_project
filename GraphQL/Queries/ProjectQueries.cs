using HotChocolate.Data;
using Microsoft.EntityFrameworkCore;
using NelsProject.Data;
using NelsProject.Models;

namespace NelsProject.GraphQL.Queries;

public class ProjectQueries
{
    [UsePaging(MaxPageSize = 100)]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Project> GetProjects(AppDbContext db)
        => db.Projects.AsNoTracking();

    public Task<Project?> GetProject(long id, AppDbContext db, CancellationToken ct)
        => db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
}