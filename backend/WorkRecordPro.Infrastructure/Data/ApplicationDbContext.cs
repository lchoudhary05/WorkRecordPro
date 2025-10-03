using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WorkRecordPro.Core.Entities;

namespace WorkRecordPro.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<User>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employer> Employers { get; set; }
    public DbSet<Employment> Employments { get; set; }
    public DbSet<Timesheet> Timesheets { get; set; }
    public DbSet<TimesheetEntry> TimesheetEntries { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<EAD> EADs { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure User entity
        builder.Entity<User>(entity =>
        {
            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired();
        });

        // Configure Employer entity
        builder.Entity<Employer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Address)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.Phone)
                .HasMaxLength(20);

            entity.Property(e => e.Email)
                .HasMaxLength(100);

            entity.Property(e => e.Website)
                .HasMaxLength(200);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired();
        });

        // Configure Employment entity
        builder.Entity<Employment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Position)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.StartDate)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired();

            entity.HasOne(e => e.User)
                .WithMany(u => u.Employments)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Employer)
                .WithMany(emp => emp.Employments)
                .HasForeignKey(e => e.EmployerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Timesheet entity
        builder.Entity<Timesheet>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.WeekStarting)
                .IsRequired();

            entity.Property(e => e.WeekEnding)
                .IsRequired();

            entity.Property(e => e.TotalHours)
                .IsRequired()
                .HasPrecision(5, 2);

            entity.Property(e => e.Status)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired();

            entity.HasOne(e => e.Employment)
                .WithMany(emp => emp.Timesheets)
                .HasForeignKey(e => e.EmploymentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure TimesheetEntry entity
        builder.Entity<TimesheetEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Date)
                .IsRequired();

            entity.Property(e => e.HoursWorked)
                .IsRequired()
                .HasPrecision(4, 2);

            entity.Property(e => e.Description)
                .HasMaxLength(500);

            entity.HasOne(e => e.Timesheet)
                .WithMany(t => t.Entries)
                .HasForeignKey(e => e.TimesheetId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Document entity
        builder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.FileUrl)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.FileSize)
                .IsRequired();

            entity.Property(e => e.MimeType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Type)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.UploadedAt)
                .IsRequired();

            entity.HasOne(e => e.Employment)
                .WithMany(emp => emp.Documents)
                .HasForeignKey(e => e.EmploymentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure EAD entity
        builder.Entity<EAD>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DocumentNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.IssueDate)
                .IsRequired();

            entity.Property(e => e.ExpirationDate)
                .IsRequired();

            entity.Property(e => e.Status)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.DocumentUrl)
                .HasMaxLength(500);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired();

            entity.HasOne(e => e.User)
                .WithMany(u => u.EADs)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
