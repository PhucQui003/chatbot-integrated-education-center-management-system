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
    public class DetailCourseConfiguration : IEntityTypeConfiguration<DetailCourse>
    {
        public void Configure(EntityTypeBuilder<DetailCourse> builder)
        {
            builder.ToTable(DetailCourseConstant.TABLE);
            builder.HasKey(x => x.ID);
            builder.Property(x => x.Active).HasDefaultValue(DetailCourseActive.NotActive);
            builder.Property(x => x.DateRegister).HasDefaultValueSql(DetailCourseConstant.DATE_REGISTER_DEFAULT_VALUE);
            builder.Property(x => x.DeletedAt).HasDefaultValue(null);

            builder.HasOne(x => x.Course).WithMany(x => x.DetailCourses)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
