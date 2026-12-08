using Microsoft.EntityFrameworkCore;

using MyMVCApp.DALEF.Entities;
using System.Collections.Generic;
using System.Text;

namespace MyMVCApp.DALEF.Context
{
    public partial class AppDbContext
    {
        public virtual DbSet<MyProgress> MyProgressResults { get; set; }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MyProgress>(entity =>
            {
                entity.HasNoKey(); // Tells EF Core this comes from a stored proc/view, not a table with a primary key
            });

            modelBuilder.Entity<Marker_Observation>(entity =>
            {
                entity.HasKey(e => e.MarkerObservationId);
            });

            modelBuilder.Entity<AreaType>(entity =>
            {
                entity.Property(e => e.AreaTypeCode).HasColumnName("AreaType");
            });
        }
    }
}
