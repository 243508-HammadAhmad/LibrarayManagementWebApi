using LibrarayManagementWebApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibrarayManagementWebApi.Configurations
{
    public class BorrowRecordConfiguration : IEntityTypeConfiguration<BorrowRecord>
    {
        public void Configure(EntityTypeBuilder<BorrowRecord> entity)
        {
            entity.ToTable("BorrowRecords");
            entity.HasKey(e => e.BorrowId)
                  .HasName("PK__BorrowRe__4295F83FD68A608D");

            entity.HasOne(d => d.Book)
                  .WithMany(p => p.BorrowRecords)
                  .HasForeignKey(d => d.BookId)
                  .OnDelete(DeleteBehavior.ClientSetNull)
                  .HasConstraintName("FK__BorrowRec__BookI__6D0D32F4");

            entity.HasOne(d => d.Member)
                  .WithMany(p => p.BorrowRecords)
                  .HasForeignKey(d => d.MemberId)
                  .OnDelete(DeleteBehavior.ClientSetNull)
                  .HasConstraintName("FK__BorrowRec__Membe__6C190EBB");
        }
    }
}