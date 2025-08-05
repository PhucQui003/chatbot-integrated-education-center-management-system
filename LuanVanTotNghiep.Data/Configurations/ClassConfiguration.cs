using LuanVanTotNghiep.Data.Constants.Entity;
using LuanVanTotNghiep.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Configurations
{
    public class ClassConfiguration : IEntityTypeConfiguration<Class>
    {
        public void Configure(EntityTypeBuilder<Class> builder)
        {
            builder.ToTable(ClassConstant.TABLE);
            builder.HasKey(x => x.ID);
            builder.Property(x => x.Name).HasMaxLength(ClassConstant.NAME_MAX_LENGTH);
            builder.Property(x => x.Status).HasDefaultValue(ClassStatus.NotStart);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql(Global.CREATED_AT_DEFAULT_VALUE);
            builder.Property(x => x.DeletedAt).HasDefaultValueSql(Global.DELETED_AT_DEFAULT_VALUE);

            builder.HasOne(x => x.Course).WithMany(x => x.ClassesNavigation)
                .HasForeignKey(x => x.CourseID)
                .OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(x => x.Center).WithMany(x => x.ClassesNavigation)
                .HasForeignKey(x => x.CenterID)
                .OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(x => x.Teacher).WithMany(x => x.ClassesNavigation)
                .HasForeignKey(x => x.TeacherID)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
