using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyTasks.Domain.Entities;

namespace StudyTasks.Infrastructure.Persistence.Configurations;

public sealed class ChecklistItemConfiguration : IEntityTypeConfiguration<ChecklistItem>
{
    public void Configure(EntityTypeBuilder<ChecklistItem> builder)
    {
        builder.ToTable("ChecklistItems");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Description).IsRequired().HasMaxLength(500);

        builder.HasOne(x => x.StudyCard)
            .WithMany(x => x.ChecklistItems)
            .HasForeignKey(x => x.StudyCardId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}