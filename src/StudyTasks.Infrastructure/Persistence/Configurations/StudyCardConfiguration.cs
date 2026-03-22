using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyTasks.Domain.Entities;

namespace StudyTasks.Infrastructure.Persistence.Configurations;

public sealed class StudyCardConfiguration : IEntityTypeConfiguration<StudyCard>
{
    public void Configure(EntityTypeBuilder<StudyCard> builder)
    {
        builder.ToTable("StudyCards");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(4000);
        builder.Property(x => x.Status).HasConversion<int>().IsRequired();
        builder.Property(x => x.Priority).HasConversion<int>().IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();

        builder.HasMany(x => x.ChecklistItems)
            .WithOne(x => x.StudyCard)
            .HasForeignKey(x => x.StudyCardId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
