using LnkMaker.Models;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LnkMaker.Context
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDatabase(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<ShortContext>(
                options => options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection"),
                    npg => npg.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorCodesToAdd: null)),
                contextLifetime: ServiceLifetime.Transient,
                optionsLifetime: ServiceLifetime.Singleton);
            return services;
        }
    }

    public class ShortContext : DbContext
    {
        public ShortContext(DbContextOptions options) : base(options) { }

        public DbSet<ShortLink> Shorts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ShortLink>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Token)
                    .HasColumnType("jsonb")
                    .HasConversion(
                        v => v.ToString(Formatting.None),
                        v => JObject.Parse(v));
                entity.Property(e => e.Expire)
                    .HasConversion(v => v.ToFileTimeUtc(), v => DateTime.FromFileTimeUtc(v));
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
