using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Resource> Resources => Set<Resource>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<BookingStatus> BookingStatuses => Set<BookingStatus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // roles
        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("roles");
            e.HasKey(x => x.Code);
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();

            e.HasData(
                new Role { Code = "Reader", Name = "Читатель" },
                new Role { Code = "Librarian", Name = "Библиотекарь" },
                new Role { Code = "Manager", Name = "Заведующий" }
            );
        });

        // booking_statuses
        modelBuilder.Entity<BookingStatus>(e =>
        {
            e.ToTable("booking_statuses");
            e.HasKey(x => x.Code);
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();

            e.HasData(
                new BookingStatus { Code = "New", Name = "Новая" },
                new BookingStatus { Code = "InProgress", Name = "В работе" },
                new BookingStatus { Code = "Closed", Name = "Закрыта" },
                new BookingStatus { Code = "Cancelled", Name = "Отменена" }
            );
        });

        // users
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Login).HasColumnName("login").HasMaxLength(50).IsRequired();
            e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
            e.Property(x => x.Role).HasColumnName("role").HasMaxLength(20).IsRequired();
            e.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(500);
            e.HasIndex(x => x.Login).IsUnique();

            e.HasOne<Role>()
                .WithMany()
                .HasForeignKey(x => x.Role)
                .HasPrincipalKey(r => r.Code)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // resources
        modelBuilder.Entity<Resource>(e =>
        {
            e.ToTable("resources");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });

        // bookings
        modelBuilder.Entity<Booking>(e =>
        {
            e.ToTable("bookings");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Number).HasColumnName("number").HasMaxLength(20).IsRequired();
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(80).IsRequired();
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(500).IsRequired();
            e.Property(x => x.ResourceId).HasColumnName("resource_id");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("NOW()");
            e.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
            e.Property(x => x.AssigneeUserId).HasColumnName("assignee_user_id");

            e.HasIndex(x => x.Number).IsUnique();
            e.HasIndex(x => x.Status).HasDatabaseName("bookings_status_idx");
            e.HasIndex(x => x.ResourceId).HasDatabaseName("bookings_resource_id_idx");
            e.HasIndex(x => x.AssigneeUserId).HasDatabaseName("bookings_assignee_user_id_idx");

            e.HasOne<Resource>()
                .WithMany()
                .HasForeignKey(x => x.ResourceId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.AssigneeUserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<BookingStatus>()
                .WithMany()
                .HasForeignKey(x => x.Status)
                .HasPrincipalKey(s => s.Code)
                .OnDelete(DeleteBehavior.Restrict);

            e.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "bookings_title_check",
                    "char_length(title) BETWEEN 5 AND 80");
                t.HasCheckConstraint(
                    "bookings_description_check",
                    "char_length(description) BETWEEN 10 AND 500");
            });
        });
    }
}