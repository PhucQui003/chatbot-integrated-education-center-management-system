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
    public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
    {
        public void Configure(EntityTypeBuilder<Attendance> builder)
        {
            builder.ToTable(AttendanceConstant.TABLE);
            builder.HasKey(x => x.ID);
            builder.Property(x => x.Date).HasDefaultValueSql(AttendanceConstant.DATE_DEFAULT_VALUE);

            builder.HasOne(x => x.Class).WithMany(x => x.AttendancesNavigation)
                .HasForeignKey(x => x.ClassID)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Student).WithMany(x => x.AttendancesNavigation)
                .HasForeignKey(x => x.StudentID)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
