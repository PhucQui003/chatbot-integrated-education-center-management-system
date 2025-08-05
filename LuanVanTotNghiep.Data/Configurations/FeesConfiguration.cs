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
    public class FeesConfiguration : IEntityTypeConfiguration<Fees>
    {
        public void Configure(EntityTypeBuilder<Fees> builder)
        {
            builder.HasKey(x => x.ID);
            builder.HasOne(x => x.Course).WithMany(x => x.FeesNavigation).HasForeignKey(x => x.CourseID);
        }
    }
}
