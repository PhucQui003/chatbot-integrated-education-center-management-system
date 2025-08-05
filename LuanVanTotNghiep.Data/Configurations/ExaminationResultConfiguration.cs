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
    public class ExaminationResultConfiguration : IEntityTypeConfiguration<ExaminationResult>
    {
        public void Configure(EntityTypeBuilder<ExaminationResult> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.Property(x => x.DeletedAt).HasDefaultValue(null);
            builder.HasOne(x => x.Student).WithMany(x => x.ExaminationResultNavigation).HasForeignKey(x => x.StudentID);
            builder.HasOne(x => x.Examination).WithMany(x => x.ExaminationResultNavigation).HasForeignKey(x => x.ExamID);
            builder.HasOne(x => x.EnglishMark).WithMany(x => x.ExaminationResultNavigation).HasForeignKey(x => x.EnglishMarkID);
            builder.HasOne(x => x.ITMark).WithMany(x => x.ExaminationResultNavigation).HasForeignKey(x => x.ITMarkID);
        }
    }
}
