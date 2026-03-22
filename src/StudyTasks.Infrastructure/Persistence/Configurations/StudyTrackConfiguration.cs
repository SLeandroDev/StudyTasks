using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyTasks.Domain.Entities;

namespace StudyTasks.Infrastructure.Persistence.Configurations;

public sealed class StudyTrackConfiguration : IEntityTypeConfiguration<StudyTrack>
{
    public void Configure(EntityTypeBuilder<StudyTrack> builder)
    {
        builder.ToTable("StudyTracks");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();

        builder.HasMany(x => x.StudyCards)
            .WithOne(x => x.StudyTrack)
            .HasForeignKey(x => x.StudyTrackId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}