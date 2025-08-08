using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Performance_Management.Models;

namespace Performance_Management.ApplicationDbContext;

public partial class PM_DbContext : DbContext
{
    public PM_DbContext()
    {
    }

    public PM_DbContext(DbContextOptions<PM_DbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Departments { get; set; }
    public virtual DbSet<DeputyGoal> DeputyGoals { get; set; }
    public virtual DbSet<DeputyOffice> DeputyOffices { get; set; }
    public virtual DbSet<Evidence> Evidences { get; set; }
    public virtual DbSet<GeneralDirectorate> GeneralDirectorates { get; set; }
    public virtual DbSet<Kpi> Kpis { get; set; }
    public virtual DbSet<Permission> Permissions { get; set; }
    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<SubGoal> SubGoals { get; set; }
    public virtual DbSet<TopGoal> TopGoals { get; set; }
    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DeptId).HasName("PK__DEPARTME__512A59ACB32A77E7");
            entity.ToTable("DEPARTMENT");
            entity.Property(e => e.DeptId).HasColumnName("DEPT_ID");
            entity.Property(e => e.DeptName)
                .HasMaxLength(150)
                .HasColumnName("DEPT_NAME");
            entity.Property(e => e.DeptoffId).HasColumnName("DEPTOFF_ID");
            entity.Property(e => e.UserId).HasColumnName("USER_ID");

            entity.HasOne(d => d.Deptoff).WithMany(p => p.Departments)
                .HasForeignKey(d => d.DeptoffId)
                .HasConstraintName("FK__DEPARTMEN__DEPTO__4E88ABD4");

            entity.HasOne(d => d.User).WithMany(p => p.Departments)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__DEPARTMEN__USER___4F7CD00D");
        });

        modelBuilder.Entity<DeputyGoal>(entity =>
        {
            entity.HasKey(e => e.DeputygoalId).HasName("PK__DEPUTY_G__1DB82D8BF3E39676");
            entity.ToTable("DEPUTY_GOAL");
            entity.Property(e => e.DeputygoalId).HasColumnName("DEPUTYGOAL_ID");
            entity.Property(e => e.DeptoffId).HasColumnName("DEPTOFF_ID");
            entity.Property(e => e.DeputygoalDueDate).HasColumnName("DEPUTYGOAL_DUE_DATE");
            entity.Property(e => e.DeputygoalNumber).HasColumnName("DEPUTYGOAL_NUMBER");
            entity.Property(e => e.DeputygoalTitle)
                .HasMaxLength(150)
                .HasColumnName("DEPUTYGOAL_TITLE");
            entity.Property(e => e.TopgoalId).HasColumnName("TOPGOAL_ID");

            entity.HasOne(d => d.Deptoff).WithMany(p => p.DeputyGoals)
                .HasForeignKey(d => d.DeptoffId)
                .HasConstraintName("FK__DEPUTY_GO__DEPTO__5070F446");

            entity.HasOne(d => d.Topgoal).WithMany(p => p.DeputyGoals)
                .HasForeignKey(d => d.TopgoalId)
                .HasConstraintName("FK__DEPUTY_GO__TOPGO__5165187F");
        });

        modelBuilder.Entity<DeputyOffice>(entity =>
        {
            entity.HasKey(e => e.DeptoffId).HasName("PK__DEPUTY_O__99F85B460F86AEFE");
            entity.ToTable("DEPUTY_OFFICE");
            entity.Property(e => e.DeptoffId).HasColumnName("DEPTOFF_ID");
            entity.Property(e => e.DeptoffMissionStatement).HasColumnName("DEPTOFF_MISSION_STATEMENT");
            entity.Property(e => e.DeptoffName)
                .HasMaxLength(150)
                .HasColumnName("DEPTOFF_NAME");
            entity.Property(e => e.DeptoffVisionStatement).HasColumnName("DEPTOFF_VISION_STATEMENT");
            entity.Property(e => e.GdId).HasColumnName("GD_ID");
            entity.Property(e => e.UserId).HasColumnName("USER_ID");

            entity.HasOne(d => d.Gd).WithMany(p => p.DeputyOffices)
                .HasForeignKey(d => d.GdId)
                .HasConstraintName("FK__DEPUTY_OF__GD_ID__52593CB8");

            entity.HasOne(d => d.User).WithMany(p => p.DeputyOffices)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__DEPUTY_OF__USER___534D60F1");
        });

        modelBuilder.Entity<Evidence>(entity =>
        {
            entity.HasKey(e => e.EvidenceId).HasName("PK__EVIDENCE__B9272A42B0358C28");
            entity.ToTable("EVIDENCE");
            entity.Property(e => e.EvidenceId).HasColumnName("EVIDENCE_ID");
            entity.Property(e => e.EvidenceAttachment)
                .HasMaxLength(255)
                .HasColumnName("EVIDENCE_ATTACHMENT");
            entity.Property(e => e.EvidenceComment).HasColumnName("EVIDENCE_COMMENT");
            entity.Property(e => e.EvidenceFailureType)
                .HasMaxLength(100)
                .HasColumnName("EVIDENCE_FAILURE_TYPE");
            entity.Property(e => e.EvidenceIsFailureRelated).HasColumnName("EVIDENCE_IS_FAILURE_RELATED");
            entity.Property(e => e.EvidenceUploadDate)
                .HasColumnType("datetime")
                .HasColumnName("EVIDENCE_UPLOAD_DATE");
            entity.Property(e => e.KpiId).HasColumnName("KPI_ID");
            entity.Property(e => e.UserId).HasColumnName("USER_ID");

            entity.HasOne(d => d.Kpi).WithMany(p => p.Evidences)
                .HasForeignKey(d => d.KpiId)
                .HasConstraintName("FK__EVIDENCE__KPI_ID__5441852A");

            entity.HasOne(d => d.User).WithMany(p => p.Evidences)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__EVIDENCE__USER_I__5535A963");
        });

        modelBuilder.Entity<GeneralDirectorate>(entity =>
        {
            entity.HasKey(e => e.GdId).HasName("PK__GENERAL___861B2FF431A95B35");
            entity.ToTable("GENERAL_DIRECTORATE");
            entity.Property(e => e.GdId).HasColumnName("GD_ID");
            entity.Property(e => e.GdMissionStatement).HasColumnName("GD_MISSION_STATEMENT");
            entity.Property(e => e.GdName)
                .HasMaxLength(150)
                .HasColumnName("GD_NAME");
            entity.Property(e => e.GdVisionStatement).HasColumnName("GD_VISION_STATEMENT");
            entity.Property(e => e.UserId).HasColumnName("USER_ID");

            entity.HasOne(d => d.User).WithMany(p => p.GeneralDirectorates)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__GENERAL_D__USER___5629CD9C");
        });

        modelBuilder.Entity<Kpi>(entity =>
        {
            entity.HasKey(e => e.KpiId).HasName("PK__KPI__CEC470B8B0899B23");
            entity.ToTable("KPI");
            entity.Property(e => e.KpiId).HasColumnName("KPI_ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("CREATED_AT");
            entity.Property(e => e.KpiActualValue).HasColumnName("KPI_ACTUAL_VALUE");
            entity.Property(e => e.KpiDueDate).HasColumnName("KPI_DUE_DATE");
            entity.Property(e => e.KpiProject)
                .HasMaxLength(255)
                .HasColumnName("KPI_PROJECT");
            entity.Property(e => e.KpiTargetValue).HasColumnName("KPI_TARGET_VALUE");
            entity.Property(e => e.KpiTitle)
                .HasMaxLength(150)
                .HasColumnName("KPI_TITLE");
            entity.Property(e => e.SubgoalId).HasColumnName("SUBGOAL_ID");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("UPDATED_AT");

            entity.HasOne(d => d.Subgoal).WithMany(p => p.Kpis)
                .HasForeignKey(d => d.SubgoalId)
                .HasConstraintName("FK__KPI__SUBGOAL_ID__571DF1D5");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.PerId).HasName("PK__PERMISSI__8FE383B39B7502A4");
            entity.ToTable("PERMISSION");
            entity.Property(e => e.PerId).HasColumnName("PER_ID");
            entity.Property(e => e.PerDescription)
                .HasMaxLength(255)
                .HasColumnName("PER_DESCRIPTION");
            entity.Property(e => e.PerName)
                .HasMaxLength(100)
                .HasColumnName("PER_NAME");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__ROLE__5AC4D222A3341046");
            entity.ToTable("ROLE");
            entity.Property(e => e.RoleId).HasColumnName("ROLE_ID");
            entity.Property(e => e.RoleName)
                .HasMaxLength(100)
                .HasColumnName("ROLE_NAME");

            entity.HasMany(d => d.Pers).WithMany(p => p.Roles)
                .UsingEntity<Dictionary<string, object>>(
                    "RolePermission",
                    r => r.HasOne<Permission>().WithMany()
                        .HasForeignKey("PerId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__ROLE_PERM__PER_I__5812160E"),
                    l => l.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__ROLE_PERM__ROLE___59063A47"),
                    j =>
                    {
                        j.HasKey("RoleId", "PerId").HasName("PK__ROLE_PER__723AEA1974067BF6");
                        j.ToTable("ROLE_PERMISSION");
                        j.IndexerProperty<int>("RoleId").HasColumnName("ROLE_ID");
                        j.IndexerProperty<int>("PerId").HasColumnName("PER_ID");
                    });
        });

        modelBuilder.Entity<SubGoal>(entity =>
        {
            entity.HasKey(e => e.SubgoalId).HasName("PK__SUB_GOAL__86C1B9C6ED8D9195");
            entity.ToTable("SUB_GOAL");
            entity.Property(e => e.SubgoalId).HasColumnName("SUBGOAL_ID");
            entity.Property(e => e.DeptId).HasColumnName("DEPT_ID");
            entity.Property(e => e.DeputygoalId).HasColumnName("DEPUTYGOAL_ID");
            entity.Property(e => e.SubgoalDueDate).HasColumnName("SUBGOAL_DUE_DATE");
            entity.Property(e => e.SubgoalNumber).HasColumnName("SUBGOAL_NUMBER");
            entity.Property(e => e.SubgoalTitle)
                .HasMaxLength(150)
                .HasColumnName("SUBGOAL_TITLE");

            entity.HasOne(d => d.Dept).WithMany(p => p.SubGoals)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK__SUB_GOAL__DEPT_I__59FA5E80");

            entity.HasOne(d => d.Deputygoal).WithMany(p => p.SubGoals)
                .HasForeignKey(d => d.DeputygoalId)
                .HasConstraintName("FK__SUB_GOAL__DEPUTY__5AEE82B9");
        });

        modelBuilder.Entity<TopGoal>(entity =>
        {
            entity.HasKey(e => e.TopgoalId).HasName("PK__TOP_GOAL__97DEA12C3AA4BF3B");
            entity.ToTable("TOP_GOAL");
            entity.Property(e => e.TopgoalId).HasColumnName("TOPGOAL_ID");
            entity.Property(e => e.GdId).HasColumnName("GD_ID");
            entity.Property(e => e.TopgoalDueDate).HasColumnName("TOPGOAL_DUE_DATE");
            entity.Property(e => e.TopgoalNumber).HasColumnName("TOPGOAL_NUMBER");
            entity.Property(e => e.TopgoalTitle)
                .HasMaxLength(150)
                .HasColumnName("TOPGOAL_TITLE");

            entity.HasOne(d => d.Gd).WithMany(p => p.TopGoals)
                .HasForeignKey(d => d.GdId)
                .HasConstraintName("FK__TOP_GOAL__GD_ID__5BE2A6F2");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__USER__F3BEEBFFC5AA2AD3");
            entity.ToTable("USER");
            entity.Property(e => e.UserId).HasColumnName("USER_ID");
            entity.Property(e => e.RoleId).HasColumnName("ROLE_ID");
            entity.Property(e => e.UserEmail)
                .HasMaxLength(150)
                .HasColumnName("USER_EMAIL");
            entity.Property(e => e.UserFirstName)
                .HasMaxLength(100)
                .HasColumnName("USER_FIRST_NAME");
            entity.Property(e => e.UserLastLoginDate)
                .HasColumnType("datetime")
                .HasColumnName("USER_LAST_LOGIN_DATE");
            entity.Property(e => e.UserLastName)
                .HasMaxLength(100)
                .HasColumnName("USER_LAST_NAME");
            entity.Property(e => e.UserOfficePhone)
                .HasMaxLength(20)
                .HasColumnName("USER_OFFICE_PHONE");
            entity.Property(e => e.UserPassword)
                .HasMaxLength(255)
                .HasColumnName("USER_PASSWORD");

            // Add the missing relationship configuration
            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__USER__ROLE_ID__5CD6CB2B");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}