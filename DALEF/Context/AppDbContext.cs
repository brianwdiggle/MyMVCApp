using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using MyMVCApp.DALEF.Entities;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Context
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<AreaType> AreaTypes { get; set; }
        public virtual DbSet<Arealink> Arealink { get; set; }
        public virtual DbSet<Area> Areas { get; set; }
        public virtual DbSet<Class> Class { get; set; }
        public virtual DbSet<Classlink> Classlink { get; set; }
        public virtual DbSet<HillAscent> HillAscent { get; set; }
        public virtual DbSet<Hill> Hills { get; set; }
        public virtual DbSet<Marker> Marker { get; set; }
        public virtual DbSet<Marker_Observation> MarkerObservation { get; set; }
        public virtual DbSet<Marker_Status> MarkerStatus { get; set; }
        public virtual DbSet<MarylynParentChild> MarylynParentChild { get; set; }
        public virtual DbSet<Walk_AssociatedFile_Type> WalkAssociatedFileTypes { get; set; }
        public virtual DbSet<Walk_AssociatedFile> Walk_AssociatedFiles { get; set; }
        public virtual DbSet<WalkType> WalkTypes { get; set; }
        public virtual DbSet<Walk> Walks { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AreaType>(entity =>
            {
                entity.HasKey(e => e.AreaTypeCode);

                entity.Property(e => e.AreaTypeCode)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.AreaTypeName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsFixedLength();
            });

            modelBuilder.Entity<Arealink>(entity =>
            {
                entity.Property(e => e.AreaLinkId).HasColumnName("AreaLinkID");

                entity.Property(e => e.AltArea).HasColumnName("Alt_Area");

                entity.Property(e => e.Arearef)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.HasOne(d => d.HillnumberNavigation)
                    .WithMany(p => p.Arealink)
                    .HasForeignKey(d => d.Hillnumber)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Arealink_Hills");
            });

            modelBuilder.Entity<Area>(entity =>
            {
                entity.HasKey(e => e.Areaname);

                entity.Property(e => e.Areaname).HasMaxLength(100);

                entity.Property(e => e.AreaType)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Arearef)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Country)
                    .IsRequired()
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Shortname)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.AreaTypeNavigation)
                    .WithMany(p => p.Areas)
                    .HasForeignKey(d => d.AreaType)
                    .HasConstraintName("FK_Areas_AreaTypes");
            });

            modelBuilder.Entity<Class>(entity =>
            {
                entity.HasKey(e => e.Classref);

                entity.Property(e => e.Classref)
                    .HasMaxLength(5)
                    .IsUnicode(false);

                entity.Property(e => e.ClassType)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Classname)
                    .IsRequired()
                    .HasMaxLength(30)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Classlink>(entity =>
            {
                entity.Property(e => e.ClasslinkId).HasColumnName("ClasslinkID");

                entity.Property(e => e.Classref)
                    .IsRequired()
                    .HasMaxLength(5)
                    .IsUnicode(false);

                entity.HasOne(d => d.ClassrefNavigation)
                    .WithMany(p => p.Classlink)
                    .HasForeignKey(d => d.Classref)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Classlink_Class");

                entity.HasOne(d => d.HillnumberNavigation)
                    .WithMany(p => p.Classlink)
                    .HasForeignKey(d => d.Hillnumber)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Classlink_Hills");
            });

            modelBuilder.Entity<HillAscent>(entity =>
            {
                entity.HasKey(e => e.AscentId);

                entity.Property(e => e.AscentId).HasColumnName("AscentID");

                entity.Property(e => e.AscentDate).HasColumnType("datetime");

                entity.Property(e => e.WalkId).HasColumnName("WalkID");

                entity.HasOne(d => d.HillnumberNavigation)
                    .WithMany(p => p.HillAscent)
                    .HasForeignKey(d => d.Hillnumber)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_HillAscent_Hills");

                entity.HasOne(d => d.Walk)
                    .WithMany(p => p.HillAscent)
                    .HasForeignKey(d => d.WalkId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_HillAscent_Walks");
            });

            modelBuilder.Entity<Hill>(entity =>
            {
                entity.HasKey(e => e.Hillnumber);

                entity.Property(e => e.Hillnumber).ValueGeneratedNever();

                entity.Property(e => e.Classification).HasMaxLength(255);

                entity.Property(e => e.Colgridref).HasMaxLength(40);

                entity.Property(e => e.Comments).HasMaxLength(255);

                entity.Property(e => e.Feature).HasMaxLength(255);

                entity.Property(e => e.FirstClimbedDate).HasColumnType("datetime");

                entity.Property(e => e.Gridref).HasMaxLength(8);

                entity.Property(e => e.Gridref10).HasMaxLength(14);

                entity.Property(e => e.Hillname)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.Map).HasMaxLength(15);

                entity.Property(e => e.Map25).HasMaxLength(20);

                entity.Property(e => e.Observations).HasMaxLength(255);

                entity.Property(e => e.Revision).HasColumnType("datetime");

                entity.Property(e => e.Section).HasColumnName("_Section");

                entity.Property(e => e.Survey).HasMaxLength(255);
            });

            modelBuilder.Entity<Marker>(entity =>
            {
                entity.Property(e => e.MarkerId).HasColumnName("MarkerID");

                entity.Property(e => e.DateLeft).HasColumnType("datetime");

                entity.Property(e => e.GpsReference)
                    .HasColumnName("GPS_Reference")
                    .HasMaxLength(14)
                    .IsFixedLength();

                entity.Property(e => e.LocationDescription)
                    .HasColumnName("Location_Description")
                    .HasColumnType("text");

                entity.Property(e => e.MarkerTitle)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(40)
                    .IsFixedLength();

                entity.Property(e => e.WalkId).HasColumnName("WalkID");

                entity.HasOne(d => d.HillnumberNavigation)
                    .WithMany(p => p.Marker)
                    .HasForeignKey(d => d.Hillnumber)
                    .HasConstraintName("FK_Marker_Hills");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Marker)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Marker_Marker_Status");

                entity.HasOne(d => d.Walk)
                    .WithMany(p => p.Marker)
                    .HasForeignKey(d => d.WalkId)
                    .HasConstraintName("FK_Marker_Walks");
            });

            modelBuilder.Entity<Marker_Observation>(entity =>
            {
                entity.ToTable("Marker_Observation");

                entity.Property(e => e.MarkerObservationId).HasColumnName("MarkerObservationID");

                entity.Property(e => e.DateOfObservation).HasColumnType("datetime");

                entity.Property(e => e.MarkerId).HasColumnName("MarkerID");

                entity.Property(e => e.ObservationText)
                    .IsRequired()
                    .HasColumnType("text");

                entity.Property(e => e.WalkId).HasColumnName("WalkID");

                entity.HasOne(d => d.Marker)
                    .WithMany(p => p.Marker_Observation)
                    .HasForeignKey(d => d.MarkerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Marker_Observation_Marker");

                entity.HasOne(d => d.Walk)
                    .WithMany(p => p.Marker_Observation)
                    .HasForeignKey(d => d.WalkId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Marker_Observation_Walks");
            });

            modelBuilder.Entity<Marker_Status>(entity =>
            {
                entity.HasKey(e => e.MarkerStatus1);

                entity.ToTable("Marker_Status");

                entity.Property(e => e.MarkerStatus1)
                    .HasColumnName("Marker_Status")
                    .HasMaxLength(40)
                    .IsFixedLength();
            });

            modelBuilder.Entity<MarylynParentChild>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.ChildRegionAreaRef)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.MarlylnParentChildId)
                    .HasColumnName("MarlylnParentChildID")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.ParentRegionAreaRef)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength();
            });

            modelBuilder.Entity<Walk_AssociatedFile_Type>(entity =>
            {
                entity.HasKey(e => e.WalkAssociatedFileType);

                entity.ToTable("Walk_AssociatedFile_Types");

                entity.Property(e => e.WalkAssociatedFileType)
                    .HasColumnName("Walk_AssociatedFile_Type")
                    .HasMaxLength(40)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Walk_AssociatedFile>(entity =>
            {
                entity.HasKey(e => e.WalkAssociatedFileId);

                entity.ToTable("Walk_AssociatedFiles");

                entity.Property(e => e.WalkAssociatedFileId).HasColumnName("Walk_AssociatedFileID");

                entity.Property(e => e.WalkAssociatedFileCaption)
                    .HasColumnName("Walk_AssociatedFile_Caption")
                    .HasColumnType("text");

                entity.Property(e => e.WalkAssociatedFileMarkerId).HasColumnName("Walk_AssociatedFile_MarkerID");

                entity.Property(e => e.WalkAssociatedFileName)
                    .IsRequired()
                    .HasColumnName("Walk_AssociatedFile_Name")
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.WalkAssociatedFileSequence).HasColumnName("Walk_AssociatedFile_Sequence");

                entity.Property(e => e.WalkAssociatedFileType)
                    .IsRequired()
                    .HasColumnName("Walk_AssociatedFile_Type")
                    .HasMaxLength(40)
                    .IsUnicode(false);

                entity.Property(e => e.WalkId).HasColumnName("WalkID");

                entity.HasOne(d => d.WalkAssociatedFileMarker)
                    .WithMany(p => p.Walk_AssociatedFiles)
                    .HasForeignKey(d => d.WalkAssociatedFileMarkerId)
                    .HasConstraintName("FK_Walk_AssociatedFiles_Marker");

                entity.HasOne(d => d.WalkAssociatedFileTypeNavigation)
                    .WithMany(p => p.WalkAssociatedFiles)
                    .HasForeignKey(d => d.WalkAssociatedFileType)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Walk_AssociatedFiles_Walk_AssociatedFile_Types");

                entity.HasOne(d => d.Walk)
                    .WithMany(p => p.Walk_AssociatedFiles)
                    .HasForeignKey(d => d.WalkId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Walk_AssociatedFiles_Walks");
            });

            modelBuilder.Entity<WalkType>(entity =>
            {
                entity.HasKey(e => e.WalkTypeString);

                entity.Property(e => e.WalkTypeString).HasMaxLength(30);
            });

            modelBuilder.Entity<Walk>(entity =>
            {
                entity.HasKey(e => e.WalkId);

                entity.Property(e => e.WalkId).HasColumnName("WalkID");

                entity.Property(e => e.WalkAreaName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.WalkCompanions).HasMaxLength(50);

                entity.Property(e => e.WalkConditions).HasMaxLength(200);

                entity.Property(e => e.WalkDate).HasColumnType("datetime");

                entity.Property(e => e.WalkDescription).HasColumnType("text");

                entity.Property(e => e.WalkEndPoint).HasMaxLength(100);

                entity.Property(e => e.WalkStartPoint).HasMaxLength(100);

                entity.Property(e => e.WalkSummary).HasMaxLength(1000);

                entity.Property(e => e.WalkTitle).HasMaxLength(100);

                entity.Property(e => e.WalkType)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.HasOne(d => d.WalkAreaNameNavigation)
                    .WithMany(p => p.Walks)
                    .HasForeignKey(d => d.WalkAreaName)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Walks_Areas");

                entity.HasOne(d => d.WalkTypeNavigation)
                    .WithMany(p => p.Walks)
                    .HasForeignKey(d => d.WalkType)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Walks_WalkTypes");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
