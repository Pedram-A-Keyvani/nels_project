using NelsProject.Models;

namespace NelsProject.GraphQL.Types;

public class ProjectType : ObjectType<Project>
{
    protected override void Configure(IObjectTypeDescriptor<Project> descriptor)
    {
        descriptor.Description("A NeLS project.");

        descriptor.Field(p => p.Id).Description("Unique project ID.");
        descriptor.Field(p => p.Name).Description("Project name.");
        descriptor.Field(p => p.Description).Description("Project description.");
        descriptor.Field(p => p.MemberCount).Description("Number of members in the project.");
        descriptor.Field(p => p.DiskUsage).Description("Disk usage in bytes.");
    }
}