using Microsoft.SemanticKernel;
using ProjectName.CheckerService.Services;
using ProjectName.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddGrpc();
// Register Semantic Kernel singleton and CheckerAgent
builder.Services.AddSingleton<Microsoft.SemanticKernel.Kernel>(sp =>
{
	var kb = Microsoft.SemanticKernel.Kernel.CreateBuilder();
	return kb.Build();
});
builder.Services.AddScoped<ProjectName.Application.Agents.CheckerAgent>();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
app.MapGrpcService<CheckerServiceImpl>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
