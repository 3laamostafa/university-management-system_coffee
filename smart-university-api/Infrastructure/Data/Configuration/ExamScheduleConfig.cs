using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configuration;

public class ExamScheduleConfig : IEntityTypeConfiguration<ExamSchedule>
{
    public void Configure(EntityTypeBuilder<ExamSchedule> builder)
    {
        builder.ToTable("exam_schedules");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.CourseId)
            .HasColumnName("course_id");

        builder.Property(e => e.SemesterId)
            .HasColumnName("semester_id");

        builder.Property(e => e.ExamDate)
            .HasColumnName("exam_date")
            .HasColumnType("datetime2");

        builder.Property(e => e.StartTime)
            .HasColumnName("start_time");

        builder.Property(e => e.EndTime)
            .HasColumnName("end_time");

        builder.Property(e => e.CommitteePlace)
            .HasColumnName("committee_place")
            .HasColumnType("varchar(200)")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(e => e.SeatRange)
            .HasColumnName("seat_range")
            .HasColumnType("varchar(50)")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasOne(e => e.Course)
            .WithMany()
            .HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Semester)
            .WithMany()
            .HasForeignKey(e => e.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.CourseId, e.SemesterId })
            .IsUnique()
            .HasDatabaseName("ix_exam_schedules_course_semester");
    }
}
