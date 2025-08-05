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
    public class SysLevelConfiguration : IEntityTypeConfiguration<SysLevel>
    {
        public void Configure(EntityTypeBuilder<SysLevel> builder)
        {
            builder.ToTable(SysLevelConstant.TABLE);
            builder.HasKey(x => x.ID);
            builder.Property(x => x.Name).HasMaxLength(SysLevelConstant.NAME_MAX_LENGTH);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql(Global.CREATED_AT_DEFAULT_VALUE);
            builder.Property(x => x.DeletedAt).HasDefaultValueSql(Global.DELETED_AT_DEFAULT_VALUE);
        }
    }
}
