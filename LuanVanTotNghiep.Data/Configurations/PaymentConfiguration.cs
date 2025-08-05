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
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable(PaymentConstant.TABLE);
            builder.HasKey(x => x.ID);
            builder.Property(x => x.Amount).HasDefaultValue(PaymentConstant.AMOUNT_DEFAULT_VALUE);
            builder.Property(x => x.PaymentDate).HasDefaultValueSql(PaymentConstant.PAYMENT_DATE_DEFAULT_VALUE);
            builder.Property(x => x.DeletedAt).HasDefaultValueSql(Global.CREATED_AT_DEFAULT_VALUE);

            // navigation
            builder.HasOne(x => x.DetailCourse).WithMany(x => x.PaymentsNavigation)
                .HasForeignKey(x => x.DetailCourseID)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
