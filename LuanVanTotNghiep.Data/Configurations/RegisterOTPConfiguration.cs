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
    public class RegisterOTPConfiguration : IEntityTypeConfiguration<RegisterOTP>
    {
        public void Configure(EntityTypeBuilder<RegisterOTP> builder)
        {
            builder.ToTable(RegisterOTPConstant.TABLE);
            builder.HasKey(x => x.ID);
            builder.Property(x => x.IsActive).HasDefaultValue(true);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql(Global.CREATED_AT_DEFAULT_VALUE);
            builder.Property(x => x.DeletedAt).HasDefaultValue(null);
        }
    }
}
