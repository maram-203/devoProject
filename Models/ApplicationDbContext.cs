using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Configuration;


namespace RetieersManagementDesktop1.Models;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }
    public virtual DbSet<Retiree> Retirees { get; set; }
    public virtual DbSet<Employee> Employee { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // 1. جلب سلسلة الاتصال من ملف App.config
            // تأكد أن الاسم "RetireesConnection" مطابق للاسم الموجود في ملف App.config
            // إضافة "" كقيمة افتراضية لمنع التحذير
            string connectionString = ConfigurationManager.ConnectionStrings["RetireesConnection"]?.ConnectionString ?? "";

            // في حال لم يجد السلسلة في App.config، سيستخدم السلسلة الافتراضية كاحتياط
            if (string.IsNullOrEmpty(connectionString))
            {
                connectionString = "Server=.;Database=RetireeDB;Trusted_Connection=True;TrustServerCertificate=True;";
            }

            optionsBuilder.UseSqlServer(connectionString, sqlServerOptionsAction: sqlOptions =>
            {
                // 2. تفعيل خاصية إعادة المحاولة (هذا هو حل مشكلة الانهيار في الصورة الأولى)
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
            });
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__AuditLog__5E5499A833A8A97F");
            entity.Property(e => e.ActionDate).HasDefaultValueSql("(getdate())");
            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs).HasConstraintName("FK__AuditLogs__UserI__3E52440B");
        });

        modelBuilder.Entity<Retiree>(entity =>
        {
            entity.HasKey(e => e.RetireeId).HasName("PK__Retirees__9686A8E702199659");
            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.Retirees)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Retirees__AddedB__3B75D760");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACB478EA42");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}