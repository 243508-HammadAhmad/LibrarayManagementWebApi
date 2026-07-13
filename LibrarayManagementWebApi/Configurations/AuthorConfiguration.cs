using LibrarayManagementWebApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibrarayManagementWebApi.Configurations
{
    public class AuthorConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> entity)
        {
            //entity.ToTable("Authors");

            entity.HasKey(e => e.AuthorId)
                  .HasName("PK__Authors__70DAFC34709578C1");

            entity.Property(e => e.Name)
                  .HasMaxLength(100);

            entity.Property(e => e.Country)
                  .HasMaxLength(100);
        }
    }
}