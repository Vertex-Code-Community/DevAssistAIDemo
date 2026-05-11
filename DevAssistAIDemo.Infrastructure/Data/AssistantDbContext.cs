using DevAssistAIDemo.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevAssistAIDemo.Infrastructure.Data;

public sealed class AssistantDbContext(DbContextOptions<AssistantDbContext> options) : DbContext(options)
{
    public DbSet<PromptHistory> PromptHistories => Set<PromptHistory>();
    public DbSet<AssistantSettings> AssistantSettings => Set<AssistantSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PromptHistory>(builder =>
        {
            builder.HasKey(item => item.Id);
            builder.Property(item => item.UserPrompt).HasMaxLength(4000).IsRequired();
            builder.Property(item => item.AssistantResponse).HasMaxLength(12000).IsRequired();
            builder.Property(item => item.Domain).HasMaxLength(80).IsRequired();
            builder.Property(item => item.ModelName).HasMaxLength(80).IsRequired();
            builder.HasIndex(item => item.CreatedAtUtc);
        });

        modelBuilder.Entity<AssistantSettings>(builder =>
        {
            builder.HasKey(item => item.Id);
            builder.Property(item => item.SystemInstruction).HasMaxLength(4000).IsRequired();
            builder.Property(item => item.AllowedDomain).HasMaxLength(80).IsRequired();
            builder.Property(item => item.DefaultModelName).HasMaxLength(80).IsRequired();
            builder.HasIndex(item => item.IsActive);
        });
    }
}
