using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configurations
{   
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> entity)
        {

            entity.ToTable("Books");
            entity.HasKey(e => e.BookId)
                  .HasName("PK__Books__3DE0C20764F95511");

            entity.HasIndex(e => e.Isbn)
                  .IsUnique()
                  .HasDatabaseName("UQ__Books__447D36EAD0A36570");

            entity.Property(e => e.Isbn)
                  .HasMaxLength(20)
                  .HasColumnName("ISBN");

            entity.Property(e => e.Title)
                  .HasMaxLength(150);

            entity.Property(e => e.Price)
          .HasConversion(
                money => money.Value,
                value => new DAL.ValueObjects.Money(value))
          .HasColumnType("decimal(10,2)");

            entity.HasOne(d => d.Author)
                  .WithMany(p => p.Books)
                  .HasForeignKey(d => d.AuthorId)
                  .OnDelete(DeleteBehavior.ClientSetNull)
                  .HasConstraintName("FK__Books__AuthorId__6754599E");

            entity.HasOne(d => d.Category)
                  .WithMany(p => p.Books)
                  .HasForeignKey(d => d.CategoryId)
                  .OnDelete(DeleteBehavior.ClientSetNull)
                  .HasConstraintName("FK__Books__CategoryI__68487DD7");

            entity.HasOne(d => d.Publisher)
                  .WithMany(p => p.Books)
                  .HasForeignKey(d => d.PublisherId)
                  .OnDelete(DeleteBehavior.ClientSetNull)
                  .HasConstraintName("FK__Books__Publisher__693CA210");

        }

    }
}