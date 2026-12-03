using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configuration;

public class PlaintConfig : IEntityTypeConfiguration<Plaint>
{
    public void Configure(EntityTypeBuilder<Plaint> builder)
    {
        builder.ToTable("plaints");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(p => p.StudentId)
            .HasColumnName("student_id");

        builder.Property(p => p.GradeId)
            .HasColumnName("grade_id");

        builder.Property(p => p.Reason)
            .HasColumnName("reason")
            .HasColumnType("varchar(500)")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(p => p.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.AdminResponse)
            .HasColumnName("admin_response")
            .HasColumnType("varchar(500)")
            .HasMaxLength(500);

        builder.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(p => p.Student)
            .WithMany()
            .HasForeignKey(p => p.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Grade)
            .WithMany()
            .HasForeignKey(p => p.GradeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => new { p.StudentId, p.GradeId })
            .IsUnique()
            .HasDatabaseName("ix_plaints_student_grade");
    }
}
