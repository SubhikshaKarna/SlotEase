using Microsoft.EntityFrameworkCore;
using SlotEase.Domain.Entities;

namespace SlotEase.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<User> Users => Set<User>();
    public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(e =>
        {
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Doctor>(e =>
        {
            e.Property(x => x.FullName).IsRequired().HasMaxLength(150);
            e.Property(x => x.Specialization).HasMaxLength(100);
            e.Property(x => x.RoomNo).HasMaxLength(20);

            e.HasOne(x => x.Department)
             .WithMany(d => d.Doctors)
             .HasForeignKey(x => x.DepartmentId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<User>(e =>
        {
            e.Property(x => x.FullName).IsRequired().HasMaxLength(150);
            e.Property(x => x.Email).IsRequired().HasMaxLength(256);
            e.Property(x => x.PasswordHash).IsRequired().HasMaxLength(500);
            e.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<DoctorSchedule>(e =>
        {
            e.Property(x => x.DayOfWeek).HasConversion<string>().HasMaxLength(10);

            e.HasOne(x => x.Doctor)
             .WithMany()
             .HasForeignKey(x => x.DoctorId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => new { x.DoctorId, x.DayOfWeek });
        });

        modelBuilder.Entity<Appointment>(e =>
        {
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Reason).HasMaxLength(500);
            e.Property(x => x.RowVersion).IsRowVersion();

            e.HasOne(x => x.Doctor)
             .WithMany()
             .HasForeignKey(x => x.DoctorId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Patient)
             .WithMany()
             .HasForeignKey(x => x.PatientUserId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => new { x.DoctorId, x.AppointmentDate, x.StartTime })
             .IsUnique()
             .HasFilter("[Status] IN ('Booked', 'CheckedIn', 'InProgress', 'Completed')")
             .HasDatabaseName("UX_Appointments_ActiveSlot");

            e.HasIndex(x => new { x.PatientUserId, x.AppointmentDate });
        });
    }
}