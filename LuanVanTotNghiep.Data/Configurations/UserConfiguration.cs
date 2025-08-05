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
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable(UserConstant.TABLE);
            builder.HasKey(x => x.ID);
            builder.Property(x => x.PasswordHash).HasMaxLength(UserConstant.PASSWORD_MAX_LENGTH);
            //builder.HasIndex(x => x.PasswordSalt).IsUnique();
            builder.Property(x => x.IsActived).HasDefaultValue(false);
            builder.Property(x => x.IsBlocked).HasDefaultValue(false);

            builder.HasOne(x => x.Role).WithMany(x => x.UsersNavigation)
                .HasForeignKey(x => x.SysRoleID)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Center).WithMany(x => x.UsersNavigation)
                .HasForeignKey(x => x.CenterID)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Student).WithOne(x => x.Account).HasForeignKey<Student>(x => x.AccountID);
        }
    }
}
