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
    public class ITMarkConfiguration : IEntityTypeConfiguration<ITMark>
    {
        public void Configure(EntityTypeBuilder<ITMark> builder)
        {
            builder.ToTable(ITMarkConstant.TABLE_NAME);
            builder.Property(x => x.Word).HasDefaultValue(0f);
            builder.Property(x => x.Excel).HasDefaultValue(0f);
            builder.Property(x => x.Powerpoint).HasDefaultValue(0f);
            builder.Property(x => x.Access).HasDefaultValue(0f);
            builder.Property(x => x.Average).HasDefaultValue(0f);
        }
    }
}
