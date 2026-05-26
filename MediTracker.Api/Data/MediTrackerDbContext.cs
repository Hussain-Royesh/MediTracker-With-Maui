using MediTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace MediTracker.Api.Data;

public sealed class MediTrackerDbContext : DbContext
{
    public MediTrackerDbContext(DbContextOptions<MediTrackerDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<MedicineItem> Medicines => Set<MedicineItem>();
    public DbSet<DoctorItem> Doctors => Set<DoctorItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedOnAdd();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(x => x.AuthToken).HasMaxLength(200);
        });

        modelBuilder.Entity<MedicineItem>(entity =>
        {
            entity.ToTable("Medicines");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Notes).HasMaxLength(500);
            entity.Property(x => x.CreatedUtc).IsRequired();
            entity.HasOne(x => x.User)
                .WithMany(x => x.Medicines)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DoctorItem>(entity =>
        {
            entity.ToTable("Doctors");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedOnAdd();
            entity.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Specialization).HasMaxLength(150).IsRequired();
            entity.Property(x => x.PhoneNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.WhatsAppNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ClinicName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.AvailableDays).HasMaxLength(100).IsRequired();
            entity.Property(x => x.AvailableTime).HasMaxLength(100).IsRequired();
            entity.Property(x => x.CreatedUtc).IsRequired();
        });
    }
}
