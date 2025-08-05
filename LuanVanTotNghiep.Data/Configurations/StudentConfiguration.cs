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
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable(StudentConstant.TABLE);
            builder.HasKey(x => x.ID);
            builder.Property(x => x.IsActive).HasDefaultValue(StudentConstant.IS_ACTIVE_DEFAULT_VALUE);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql(Global.CREATED_AT_DEFAULT_VALUE);
            builder.Property(x => x.DeletedAt).HasDefaultValueSql(Global.DELETED_AT_DEFAULT_VALUE);

            builder.HasMany(x => x.Classes).WithMany(x => x.Students);

            builder.HasOne(x => x.Center).WithMany(x => x.StudentsNavigation)
                .HasForeignKey(x => x.CenterID)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
