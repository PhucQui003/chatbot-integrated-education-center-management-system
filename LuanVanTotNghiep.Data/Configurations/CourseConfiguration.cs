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
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable(CourseConstant.TABLE);
            builder.HasKey(x => x.ID);
            builder.Property(x => x.Name).HasMaxLength(CourseConstant.NAME_MAX_LENGTH);
            builder.Property(x => x.Lesson).HasDefaultValue(CourseConstant.LESSON_DEFAULT_VALUE);
            builder.Property(x => x.Price).HasDefaultValue(CourseConstant.PRICE_DEFAULT_VALUE);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql(Global.CREATED_AT_DEFAULT_VALUE);
            builder.Property(x => x.DeletedAt).HasDefaultValueSql(Global.DELETED_AT_DEFAULT_VALUE);

            builder.HasOne(x => x.SysLevel).WithMany(x => x.CourseNavigation)
                .HasForeignKey(x => x.LevelID)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
