using LibrarayManagementWebApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibrarayManagementWebApi.Data.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> entity)
        {
            entity.HasKey(e => e.CategoryId)
                  .HasName("PK__Categori__19093A0B1CA82023");

            entity.HasIndex(e => e.CategoryName)
                  .IsUnique()
                  .HasDatabaseName("UQ__Categori__8517B2E0ACC49F2B");

            entity.Property(e => e.CategoryName)
                  .HasMaxLength(100);
        }
    }
}