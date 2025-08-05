using LuanVanTotNghiep.Data.Configurations;
using LuanVanTotNghiep.DTO;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data
{
    public class LuanVanTotNghiepDbContext : DbContext
    {
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Center> Centers { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<DetailCourse> DetailCourses { get; set; }
        public DbSet<EnglishMark> EnglishMarks { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<SysLevel> SysLevels { get; set; }
        public DbSet<SysRole> SysRoles { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<RegisterOTP> RegisterOTP { get; set; }
        public DbSet<Examination> Examinations { get; set; }
        public DbSet<ExaminationInformation> ExaminationInformations { get; set; }
        public DbSet<ExaminationResult> ExaminationResults { get; set; }
        public DbSet<ITMark> ITMarks { get; set; }
        public DbSet<Fees> Fees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=QUI;Initial Catalog=LuanVanTotNghiep;Integrated Security=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new AttendanceConfiguration());
            modelBuilder.ApplyConfiguration(new CenterConfiguration());
            modelBuilder.ApplyConfiguration(new ClassConfiguration());
            modelBuilder.ApplyConfiguration(new CourseConfiguration());
            modelBuilder.ApplyConfiguration(new DetailCourseConfiguration());
            modelBuilder.ApplyConfiguration(new EnglishMarkConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentConfiguration());
            modelBuilder.ApplyConfiguration(new StudentConfiguration());
            modelBuilder.ApplyConfiguration(new SysLevelConfiguration());
            modelBuilder.ApplyConfiguration(new SysRoleConfiguration());
            modelBuilder.ApplyConfiguration(new TeacherConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new RegisterOTPConfiguration());
            modelBuilder.ApplyConfiguration(new ExaminationConfiguration());
            modelBuilder.ApplyConfiguration(new ExaminationInformationConfiguration());
            modelBuilder.ApplyConfiguration(new ExaminationResultConfiguration());
            modelBuilder.ApplyConfiguration(new ITMarkConfiguration());
            modelBuilder.ApplyConfiguration(new FeesConfiguration());
        }
    }
}
