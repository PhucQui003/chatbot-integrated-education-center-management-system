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
    public class SysRoleConfiguration : IEntityTypeConfiguration<SysRole>
    {
        public void Configure(EntityTypeBuilder<SysRole> builder)
        {
            builder.ToTable(SysRoleConstant.TABLE);
            builder.HasKey(x => x.ID);
            builder.Property(x => x.Name).HasMaxLength(SysRoleConstant.NAME_MAX_LENGTH);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql(Global.CREATED_AT_DEFAULT_VALUE);
        }
    }
}
