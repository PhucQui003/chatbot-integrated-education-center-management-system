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
    public class ExaminationInformationConfiguration : IEntityTypeConfiguration<ExaminationInformation>
    {
        public void Configure(EntityTypeBuilder<ExaminationInformation> builder)
        {
            builder.HasKey(x => x.ID);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.Property(x => x.DeletedAt).HasDefaultValue(null);
            builder.HasMany(x => x.StudentsNavigation).WithMany(x => x.ExaminationInformationsNavigation);
            builder.HasMany(x => x.Teachers).WithMany(x => x.ExaminationInformationsNavigation);
            builder.Property(x => x.Remarks).HasDefaultValue(null);
            builder.HasOne(x => x.Examination).WithMany(x => x.ExaminationInformationsNavigation).HasForeignKey(x => x.ExaminationID).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
