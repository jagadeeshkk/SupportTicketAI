using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.DependencyInjection;
using SupportTicketAI.Agents;
using SupportTicketAI.Domain.Interfaces;
using SupportTicketAI.Infrastructure.OpenAI;
using SupportTicketAI.Infrastructure.Qdrant;
using SupportTicketAI.Web.Components;
using static System.Net.WebRequestMethods;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

builder.Services.AddSingleton<OpenAIService>();

builder.Services.AddScoped<ITicketRepository, TicketRepository>(sp =>
{
    var endpoint= new CosmosClient(
        "https://localhost:8081/",
        "C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw=="
    );
    return new TicketRepository(endpoint, "SupportTicketDB", "Tickets");
});

builder.Services.AddHttpClient<QdrantService>(sp =>
{
    sp.BaseAddress = new Uri("http://localhost:6333");
});

builder.Services.AddScoped<IAgentService, ResolutionAgent>();
builder.Services.AddScoped<IAgentService, RetrievalAgent>();
builder.Services.AddScoped<IAgentService, EscalationAgent>();
builder.Services.AddScoped<IAgentService, IntentAgent>();
builder.Services.AddScoped<IAgentService, ReasoningAgent>();
builder.Services.AddScoped<IOpenAIService, OpenAIService>();
builder.Services.AddScoped<IAgentService, ResolutionAgent>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
