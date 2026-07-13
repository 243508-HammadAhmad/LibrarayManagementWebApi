using LibrarayManagementWebApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibrarayManagementWebApi.Configurations
{
    public class PublisherConfiguration : IEntityTypeConfiguration<Publisher>
    {
        public void Configure(EntityTypeBuilder<Publisher> entity)
        {
            entity.ToTable("Publishers");
            entity.HasKey(e => e.PublisherId)
                  .HasName("PK__Publishe__4C657FAB69DCDD89");

            entity.Property(e => e.PublisherName)
                  .HasMaxLength(100);

            entity.Property(e => e.City)
                  .HasMaxLength(100);
        }
    }
}