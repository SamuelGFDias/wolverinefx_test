using JasperFx;
using JasperFx.CodeGeneration;
using Microsoft.AspNetCore.Mvc;
using Wolverine;
using WolverineTest.Api.Handlers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddJasperFx();

builder.Host.UseWolverine(opt =>
{
    opt.Durability.Mode = DurabilityMode.Solo;
    opt.Durability.Mode = DurabilityMode.MediatorOnly;
    opt.CodeGeneration.TypeLoadMode = TypeLoadMode.Static;
    opt.UseRuntimeCompilation();
}, ExtensionDiscovery.ManualOnly);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/", async (
    [FromBody] TestCommand command,
    IMessageBus bus) =>
{
    await bus.InvokeAsync(command);
});

return await app.RunJasperFxCommands(args);