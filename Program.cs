using Microsoft.EntityFrameworkCore;
using NelsProject.Data;
using NelsProject.GraphQL.Mutations;
using NelsProject.GraphQL.Queries;
using NelsProject.GraphQL.Types;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration["POSTGRESQL_CONNECTION_STRING"]
    ?? throw new InvalidOperationException("Connection string 'POSTGRESQL_CONNECTION_STRING' not found in environment variables.");

builder.Services
    .AddDbContextFactory<AppDbContext>(o => o.UseNpgsql(connectionString));

builder.Services
    .AddGraphQLServer()
    .AddQueryType<ProjectQueries>()
    .AddMutationType<ProjectMutations>()
    .AddType<ProjectType>()
    .AddType<CreateProjectSuccessPayload>()
    .AddType<CreateProjectErrorPayload>()
    .AddFiltering()
    .AddSorting()
    .AddProjections()
    .ModifyCostOptions(o =>
    {
        o.MaxFieldCost = 5000;
        o.MaxTypeCost = 5000;
    });

var app = builder.Build();

app.MapGet("/", () => "Welcome to the Nels Project Service GraphQL API! Access the GraphQL endpoint at /graphql");
app.MapGraphQL("/graphql");

app.Run();