using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RepairRequest> RepairRequests => Set<RepairRequest>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var site = model.Entity<Site>();
        site.ToTable("sites", t => t.HasCheckConstraint("sites_name_check", "btrim(name) <> ''"));
        site.HasKey(s => s.Id);
        site.Property(s => s.Id).HasColumnName("id").UseIdentityByDefaultColumn().HasIdentityOptions(startValue: 8);
        site.Property(s => s.Name).HasColumnName("name").IsRequired();
        site.HasAlternateKey(s => s.Name);
        site.HasData(
            new Site { Id = 2, Name = "Водозабор" },
            new Site { Id = 4, Name = "Охлаждение" },
            new Site { Id = 7, Name = "Машинный зал" });

        var user = model.Entity<User>();
        user.ToTable("users", t =>
        {
            t.HasCheckConstraint("users_name_check", "btrim(name) <> ''");
            t.HasCheckConstraint("users_role_check", "role IN ('Dispatcher', 'Engineer', 'ChiefEngineer')");
        });
        user.HasKey(u => u.Id);
        user.Property(u => u.Id).HasColumnName("id").UseIdentityByDefaultColumn().HasIdentityOptions(startValue: 20);
        user.Property(u => u.Name).HasColumnName("name").IsRequired();
        user.Property(u => u.Role).HasColumnName("role").IsRequired();
        user.Property(u => u.Login).HasColumnName("login").HasMaxLength(80);
        user.Property(u => u.PasswordHash).HasColumnName("password_hash");
        user.HasIndex(u => u.Login).IsUnique();
        user.HasData(
            new User { Id = 3, Name = "Ольга Соколова", Role = "Dispatcher" },
            new User { Id = 5, Name = "Иван Орлов", Role = "Engineer" },
            new User { Id = 17, Name = "Анна Белова", Role = "Engineer" },
            new User { Id = 18, Name = "Марат Сафин", Role = "Engineer" },
            new User { Id = 19, Name = "Лев Петров", Role = "ChiefEngineer" });

        // Нумерация не зависит от перезапусков API и одновременных POST.
        model.HasSequence<long>("repair_request_numbers").StartsAt(1000);
        var request = model.Entity<RepairRequest>();
        request.ToTable("repair_requests", t =>
        {
            t.HasCheckConstraint("repair_requests_number_check", "btrim(number) <> ''");
            t.HasCheckConstraint("repair_requests_title_check", "char_length(btrim(title)) BETWEEN 5 AND 80");
            t.HasCheckConstraint("repair_requests_description_check", "char_length(btrim(description)) BETWEEN 10 AND 500");
            t.HasCheckConstraint("repair_requests_status_check", "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
            t.HasCheckConstraint("repair_requests_work_check", """
                (status = 'New' AND started_at IS NULL AND finished_at IS NULL)
                OR (status = 'InProgress' AND assignee_user_id IS NOT NULL
                    AND started_at IS NOT NULL AND finished_at IS NULL)
                OR (status IN ('Closed', 'Cancelled') AND assignee_user_id IS NOT NULL
                    AND started_at IS NOT NULL AND finished_at IS NOT NULL)
                """);
            t.HasCheckConstraint("repair_requests_time_check", """
                (started_at IS NULL OR started_at >= created_at)
                AND (finished_at IS NULL OR finished_at >= started_at)
                """);
            t.HasCheckConstraint("repair_requests_reason_check", """
                (status = 'Cancelled' AND cancellation_reason IS NOT NULL AND btrim(cancellation_reason) <> '')
                OR (status <> 'Cancelled' AND cancellation_reason IS NULL)
                """);
        });
        request.HasKey(r => r.Id);
        request.Property(r => r.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        request.Property(r => r.Number).HasColumnName("number").IsRequired()
            .HasDefaultValueSql("'НР-' || nextval('repair_request_numbers')::text");
        request.HasIndex(r => r.Number).IsUnique().HasDatabaseName("repair_requests_number_key");
        request.Property(r => r.Title).HasColumnName("title").HasColumnType("text").HasMaxLength(80).IsRequired();
        request.Property(r => r.Description).HasColumnName("description").HasColumnType("text").HasMaxLength(500).IsRequired();
        request.Property(r => r.Status).HasColumnName("status").HasDefaultValue("New").IsConcurrencyToken();
        request.Property(r => r.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
        request.Property(r => r.StartedAt).HasColumnName("started_at");
        request.Property(r => r.FinishedAt).HasColumnName("finished_at");
        request.Property(r => r.CancellationReason).HasColumnName("cancellation_reason");
        request.Property(r => r.SiteId).HasColumnName("site_id");
        request.Property(r => r.CreatedByUserId).HasColumnName("created_by_user_id");
        request.Property(r => r.AssigneeUserId).HasColumnName("assignee_user_id").IsConcurrencyToken();
        request.HasOne(r => r.Site).WithMany().HasForeignKey(r => r.SiteId).OnDelete(DeleteBehavior.NoAction);
        request.HasOne<User>().WithMany().HasForeignKey(r => r.CreatedByUserId).OnDelete(DeleteBehavior.NoAction);
        request.HasOne(r => r.Assignee).WithMany().HasForeignKey(r => r.AssigneeUserId).OnDelete(DeleteBehavior.NoAction);
        request.HasIndex(r => r.Status).HasDatabaseName("repair_requests_status_idx");
        request.HasIndex(r => r.SiteId).HasDatabaseName("repair_requests_site_id_idx");
    }
}
