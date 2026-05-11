using DevAssistAIDemo.Core.Options;
using DevAssistAIDemo.Core.Entities;
using DevAssistAIDemo.Infrastructure;
using DevAssistAIDemo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure();
builder.Services.AddDbContext<AssistantDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.Configure<OpenAiOptions>(builder.Configuration.GetSection(OpenAiOptions.SectionName));
builder.Services.Configure<AssistantDomainOptions>(builder.Configuration.GetSection(AssistantDomainOptions.SectionName));
builder.Services.AddCors(options =>
{
    options.AddPolicy("ui", policy => policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AssistantDbContext>();
    await dbContext.Database.MigrateAsync();

    if (await dbContext.AssistantSettings.AnyAsync() is false)
    {
        var openAiOptions = builder.Configuration
            .GetSection(OpenAiOptions.SectionName)
            .Get<OpenAiOptions>() ?? new OpenAiOptions();
        var allowedDomains = builder.Configuration
            .GetSection(AssistantDomainOptions.SectionName)
            .Get<AssistantDomainOptions>()?.AllowedDomains ?? [];
        var allowedDomainValue = allowedDomains.Count is 0 ? "dotnet" : string.Join(',', allowedDomains);

        dbContext.AssistantSettings.Add(new AssistantSettings
        {
            Id = Guid.NewGuid(),
            SystemInstruction = "You are a precise enterprise AI assistant.",
            AllowedDomain = allowedDomainValue,
            DefaultModelName = openAiOptions.DefaultModel,
            Temperature = openAiOptions.Temperature,
            MaxOutputTokens = openAiOptions.MaxOutputTokens,
            IsActive = true,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });

        await dbContext.SaveChangesAsync();
    }
}

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors("ui");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
