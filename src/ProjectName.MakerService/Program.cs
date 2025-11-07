using Microsoft.SemanticKernel;
using ProjectName.MakerService.Services;
using ProjectName.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddGrpc();
// Register Semantic Kernel singleton (safe no-op builder) and MakerAgent
builder.Services.AddSingleton<Microsoft.SemanticKernel.Kernel>(sp =>
{
	var kb = Microsoft.SemanticKernel.Kernel.CreateBuilder();
	return kb.Build();
});
builder.Services.AddScoped<ProjectName.Application.Agents.MakerAgent>();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
app.MapGrpcService<MakerServiceImpl>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
