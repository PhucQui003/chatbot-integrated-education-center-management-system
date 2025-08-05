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
    public class ExaminationConfiguration : IEntityTypeConfiguration<Examination>
    {
        public void Configure(EntityTypeBuilder<Examination> builder)
        {
            builder.HasKey(x => x.ID);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.Property(x => x.Status).HasDefaultValue(ExamStatus.NotStart);
            builder.HasOne(x => x.Course).WithOne(x => x.Examination).HasForeignKey<Examination>(x => x.CourseID).OnDelete(DeleteBehavior.NoAction);
            builder.Property(x => x.DeletedAt).HasDefaultValue(null);
            builder.HasOne(x => x.Center).WithMany(x => x.ExaminationNavigation).HasForeignKey(x => x.CenterID).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
