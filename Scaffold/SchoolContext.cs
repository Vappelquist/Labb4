using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Labb4.Scaffold;

public partial class SchoolContext : DbContext
{
    public SchoolContext()
    {
    }

    public SchoolContext(DbContextOptions<SchoolContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BaseSalary> BaseSalaries { get; set; }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<FinalGrade> FinalGrades { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<HeadTeacher> HeadTeachers { get; set; }

    public virtual DbSet<Staff> Staff { get; set; }

    public virtual DbSet<StaffGroup> StaffGroups { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Title> Titles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=School;integrated security=true;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BaseSalary>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BaseSalary");

            entity.HasOne(d => d.IdNavigation).WithMany()
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BaseSalary_Title");
        });

        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Class__3214EC27A08BC827");

            entity.ToTable("Class");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Hteacher).HasColumnName("HTeacher");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.HteacherNavigation).WithMany(p => p.Classes)
                .HasForeignKey(d => d.Hteacher)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Class_Staff");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Course__3214EC0793D5A654");

            entity.ToTable("Course");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Course1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Course");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Courses)
                .HasForeignKey(d => d.TeacherId)
                .HasConstraintName("FK_Course_Staff");
        });

        modelBuilder.Entity<FinalGrade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FinalGra__3214EC071850498B");

            entity.Property(e => e.GradeDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Course).WithMany(p => p.FinalGrades)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Final_Grades_Course");

            entity.HasOne(d => d.Grade).WithMany(p => p.FinalGrades)
                .HasForeignKey(d => d.GradeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Final_Grades_Grades");

            entity.HasOne(d => d.Student).WithMany(p => p.FinalGrades)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Final_Grades_Student");

            entity.HasOne(d => d.TeacherNavigation).WithMany(p => p.FinalGrades)
                .HasForeignKey(d => d.Teacher)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Final_Grades_Staff");
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Grades__3214EC0762277403");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Grade1)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Grade");
        });

        modelBuilder.Entity<HeadTeacher>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HeadTeac__3214EC0761C92890");

            entity.ToTable("HeadTeacher");

            entity.Property(e => e.IsHt)
                .HasMaxLength(3)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Staff__3214EC07C7FA00D0");

            entity.Property(e => e.Firstname)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.IsHt).HasColumnName("IsHT");
            entity.Property(e => e.Lastname)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StartDate).HasColumnType("datetime");

            entity.HasOne(d => d.IsHtNavigation).WithMany(p => p.Staff)
                .HasForeignKey(d => d.IsHt)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Staff_HeadTeacher");

            entity.HasOne(d => d.TitleNavigation).WithMany(p => p.Staff)
                .HasForeignKey(d => d.Title)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Staff_Title");
        });

        modelBuilder.Entity<StaffGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StaffGro__3214EC0711070523");

            entity.ToTable("StaffGroup");

            entity.Property(e => e.Groupname)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Student__3214EC078BBC05C9");

            entity.ToTable("Student");

            entity.Property(e => e.Firstname)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Lastname)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Sclass).HasColumnName("SClass");

            entity.HasOne(d => d.SclassNavigation).WithMany(p => p.Students)
                .HasForeignKey(d => d.Sclass)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Student_Class");
        });

        modelBuilder.Entity<Title>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Title__3214EC076E03E1FE");

            entity.ToTable("Title");

            entity.Property(e => e.Title1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Title");

            entity.HasOne(d => d.Group).WithMany(p => p.Titles)
                .HasForeignKey(d => d.GroupId)
                .HasConstraintName("FK_Title_StaffGroup");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
