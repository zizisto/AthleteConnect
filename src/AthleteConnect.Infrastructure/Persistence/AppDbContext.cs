using AthleteConnect.Domain.Entities.Contacts;
using AthleteConnect.Domain.Entities.Events;
using AthleteConnect.Domain.Entities.Messaging;
using AthleteConnect.Domain.Interfaces;
using AthleteConnect.Infrastructure.EntityConfigurations;
using AthleteConnect.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AthleteConnect.Infrastructure.Persistence
{
    public class AppDbContext : AuditableIdentityContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        // TODO: Add DbSets for Domain aggregates
        // public DbSet<Conversation> Conversations => Set<Conversation>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
        public DbSet<EventInterest> EventInterests => Set<EventInterest>();
        //public DbSet<Geofence> Geofences => Set<Geofence>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            builder.ApplyConfiguration(new UserEntityTypeConfiguration());
            builder.ApplyConfiguration(new RolesEntityTypeConfiguration());
                        

            builder.Entity<ApplicationUserRole>(entity =>
            {
                entity.ToTable("UserRoles");
                // Primary key
                entity.HasKey(r => new { r.UserId, r.RoleId });
            });

            builder.Entity<ApplicationUserClaim>(entity =>
            {
                entity.ToTable("UserClaims");
            });

            builder.Entity<ApplicationUserLogin>(entity =>
            {
                entity.ToTable("UserLogins");
            });

            builder.Entity<ApplicationRoleClaim>(entity =>
            {
                entity.ToTable("RoleClaims");

            });

            builder.Entity<ApplicationUserToken>(entity =>
            {
                entity.ToTable("UserTokens");

                // Limit the size of the composite key columns due to common DB restrictions
                entity.Property(t => t.LoginProvider).HasMaxLength(128);
                entity.Property(t => t.Name).HasMaxLength(128);
            });
            // TODO: Apply configurations from assembly if using IEntityTypeConfiguration
            // builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
