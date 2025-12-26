using System;
using System.Collections.Generic;
using Entities.Data;
using Microsoft.EntityFrameworkCore;

namespace Entities.Data.Context;

public partial class HospitalAutomationDbContext : DbContext
{
    public HospitalAutomationDbContext()
    {
    }

    public HospitalAutomationDbContext(DbContextOptions<HospitalAutomationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Discharge> Discharges { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<Polyclinic> Polyclinics { get; set; }

    public virtual DbSet<Procedure> Procedures { get; set; }

    public virtual DbSet<Referral> Referrals { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=HospitalAutomationDB;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Turkish_CI_AS");

        modelBuilder.Entity<Discharge>(entity =>
        {
            entity.Property(e => e.DischargeDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PaymentMethod).HasMaxLength(20);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Referral).WithMany(p => p.Discharges)
                .HasForeignKey(d => d.ReferralId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Discharges_Referrals");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasIndex(e => e.PatientId, "IX_Patients_PatientId").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.BirthDate).HasColumnType("datetime");
            entity.Property(e => e.BirthPlace).HasMaxLength(50);
            entity.Property(e => e.BloodType).HasMaxLength(10);
            entity.Property(e => e.EmergencyContactName).HasMaxLength(50);
            entity.Property(e => e.EmergencyContactPhone).HasMaxLength(20);
            entity.Property(e => e.EmergencyContactSsn)
                .HasMaxLength(20)
                .HasColumnName("EmergencyContactSSN");
            entity.Property(e => e.FatherName).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.InsuranceAgency).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.MaritalStatus).HasMaxLength(20);
            entity.Property(e => e.MotherName).HasMaxLength(50);
            entity.Property(e => e.NationalId).HasMaxLength(11);
            entity.Property(e => e.PatientId).HasMaxLength(20);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.SocialSecurityNumber).HasMaxLength(20);
        });

        modelBuilder.Entity<Polyclinic>(entity =>
        {
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PolyclinicName).HasMaxLength(50);
        });

        modelBuilder.Entity<Procedure>(entity =>
        {
            entity.Property(e => e.ProcedureName).HasMaxLength(50);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Referral>(entity =>
        {
            entity.Property(e => e.Hour).HasMaxLength(10);
            entity.Property(e => e.IsDischarged).HasDefaultValue(false);
            entity.Property(e => e.Quantity).HasDefaultValue(1);
            entity.Property(e => e.ReferralDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Patient).WithMany(p => p.Referrals)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Referrals_Patients");

            entity.HasOne(d => d.Polyclinic).WithMany(p => p.Referrals)
                .HasForeignKey(d => d.PolyclinicId)
                .HasConstraintName("FK_Referrals_Polyclinics");

            entity.HasOne(d => d.Procedure).WithMany(p => p.Referrals)
                .HasForeignKey(d => d.ProcedureId)
                .HasConstraintName("FK_Referrals_Procedures");

            entity.HasOne(d => d.User).WithMany(p => p.Referrals)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Referrals_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.UserCode, "IX_Users_UserCode").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.BirthDate).HasColumnType("datetime");
            entity.Property(e => e.BirthPlace).HasMaxLength(50);
            entity.Property(e => e.BloodType).HasMaxLength(10);
            entity.Property(e => e.FatherName).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.HireDate).HasColumnType("datetime");
            entity.Property(e => e.HomePhone).HasMaxLength(20);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.MaritalStatus).HasMaxLength(20);
            entity.Property(e => e.MobilePhone).HasMaxLength(20);
            entity.Property(e => e.MotherName).HasMaxLength(50);
            entity.Property(e => e.NationalId).HasMaxLength(11);
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.Role).HasMaxLength(10);
            entity.Property(e => e.Salary).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Title).HasMaxLength(20);
            entity.Property(e => e.UserCode).HasMaxLength(20);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
