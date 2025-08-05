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
    public class EnglishMarkConfiguration : IEntityTypeConfiguration<EnglishMark>
    {
        public void Configure(EntityTypeBuilder<EnglishMark> builder)
        {
            builder.ToTable(MarkConstant.TABLE);
            builder.HasKey(x => x.ID);
            builder.Property(x => x.Listening).HasDefaultValue(MarkConstant.LISTENING_DEFAULT_VALUE);
            builder.Property(x => x.Writting).HasDefaultValue(MarkConstant.WRITTING_DEFAULT_VALUE);
            builder.Property(x => x.Reading).HasDefaultValue(MarkConstant.READING_DEFAULT_VALUE);
            builder.Property(x => x.Speaking).HasDefaultValue(MarkConstant.SPEAKING_DEFAULT_VALUE);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql(Global.CREATED_AT_DEFAULT_VALUE);
            builder.Property(x => x.DeletedAt).HasDefaultValueSql(Global.DELETED_AT_DEFAULT_VALUE);

            builder.HasOne(x => x.DetailCourse).WithMany(x => x.EnglishMarksNavigation)
                .HasForeignKey(x => x.DetailCourseID)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }   
}
