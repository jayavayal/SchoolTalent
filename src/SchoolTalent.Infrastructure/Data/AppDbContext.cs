using Microsoft.EntityFrameworkCore;
using SchoolTalent.Domain.Entities;

namespace SchoolTalent.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Talent> Talents => Set<Talent>();
    public DbSet<Achievement> Achievements => Set<Achievement>();
    public DbSet<PortfolioItem> Portfolio => Set<PortfolioItem>();
    public DbSet<AuditionProfile> AuditionProfiles => Set<AuditionProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(e =>
        {
            e.ToTable("Students");
            e.HasKey(x => x.StudentId);
            e.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
            e.Property(x => x.ProfilePhoto).HasMaxLength(500);
            e.Property(x => x.Bio).HasMaxLength(2000);
            e.Property(x => x.School).HasMaxLength(200);
            e.Property(x => x.GradeYear).HasMaxLength(50);
            e.Property(x => x.PhoneNumber).HasMaxLength(30);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            e.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Talent>(e =>
        {
            e.ToTable("Talents");
            e.HasKey(x => x.TalentId);
            e.Property(x => x.TalentName).HasMaxLength(150).IsRequired();
            e.Property(x => x.Description).HasMaxLength(2000);
            e.Property(x => x.VideoUrl).HasMaxLength(500);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            e.Property(x => x.Category).HasConversion<string>().HasMaxLength(30).IsRequired();
            e.HasCheckConstraint("CK_Talents_ProficiencyLevel", "[ProficiencyLevel] IS NULL OR [ProficiencyLevel] BETWEEN 1 AND 10");
            e.HasCheckConstraint("CK_Talents_YearsOfExperience", "[YearsOfExperience] IS NULL OR [YearsOfExperience] >= 0");

            e.HasOne(x => x.Student)
                .WithMany(x => x.Talents)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Achievement>(e =>
        {
            e.ToTable("Achievements");
            e.HasKey(x => x.AchievementId);
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Description).HasMaxLength(2000);
            e.Property(x => x.IssuingOrganization).HasMaxLength(200);
            e.Property(x => x.CertificateUrl).HasMaxLength(500);
            e.Property(x => x.AchievementType).HasConversion<string>().HasMaxLength(30).IsRequired();

            e.HasOne(x => x.Student)
                .WithMany(x => x.Achievements)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PortfolioItem>(e =>
        {
            e.ToTable("Portfolio");
            e.HasKey(x => x.PortfolioId);
            e.Property(x => x.MediaType).HasConversion<string>().HasMaxLength(20).IsRequired();
            e.Property(x => x.MediaUrl).HasMaxLength(500).IsRequired();
            e.Property(x => x.Caption).HasMaxLength(500);
            e.Property(x => x.DisplayOrder).HasDefaultValue(0);
            e.Property(x => x.UploadedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            e.HasOne(x => x.Student)
                .WithMany(x => x.PortfolioItems)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AuditionProfile>(e =>
        {
            e.ToTable("AuditionProfiles");
            e.HasKey(x => x.ProfileId);
            e.Property(x => x.IsPublic).HasDefaultValue(true);
            e.Property(x => x.Tagline).HasMaxLength(250);
            e.Property(x => x.AvailableFor).HasMaxLength(500);
            e.Property(x => x.SocialLinks).HasColumnType("nvarchar(max)");
            e.Property(x => x.LastUpdated).HasDefaultValueSql("SYSUTCDATETIME()");

            e.HasOne(x => x.Student)
                .WithOne(x => x.AuditionProfile)
                .HasForeignKey<AuditionProfile>(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => x.StudentId).IsUnique();
        });
    }
}

