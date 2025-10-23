// ReSharper disable UnusedAutoPropertyAccessor.Global
using LS_MI_Service.Models;
using Microsoft.EntityFrameworkCore;

namespace LS_MI_Service.Data
{
    public class MiContext : DbContext
    {
        public MiContext()
        {
        }

        public MiContext(DbContextOptions<MiContext> options)
            : base(options)
        {
        }
        public DbSet<Ratings> Ratings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ratings>(entity =>
            {
                entity.HasKey(e => e.RUid);

                entity.Property(e => e.RUid).HasColumnName("R_UID");

                entity.Property(e => e.RApplUid).HasColumnName("R_APPL_UID");

                entity.Property(e => e.RPersonalClientId)
                    .IsRequired()
                    .HasColumnName("R_PersonalClientId")
                    .HasMaxLength(10);

                entity.Property(e => e.RProvider)
                    .IsRequired()
                    .HasColumnName("R_Provider")
                    .HasMaxLength(255);

                entity.Property(e => e.RRiskBenefitId)
                    .IsRequired()
                    .HasColumnName("R_RiskBenefitId")
                    .HasMaxLength(10);

                entity.Property(e => e.RRiskEvent)
                    .IsRequired()
                    .HasColumnName("R_RiskEvent")
                    .HasMaxLength(255);

                entity.Property(e => e.RTotalRating).HasColumnName("R_TotalRating");

                entity.Property(e => e.RType)
                    .IsRequired()
                    .HasColumnName("R_Type")
                    .HasMaxLength(10);
            });
        }
    }
}
