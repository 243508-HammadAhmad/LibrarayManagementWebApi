using LibrarayManagementWebApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibrarayManagementWebApi.Configurations
{
    public class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> entity)
        {
            entity.ToTable("Members");
            entity.HasKey(e => e.MemberId)
                  .HasName("PK__Members__0CF04B1857B759FD");

            entity.HasIndex(e => e.Email)
                  .IsUnique()
                  .HasDatabaseName("UQ__Members__A9D10534033AABDA");

            entity.Property(e => e.FullName)
                  .HasMaxLength(100);

            entity.Property(e => e.Email)
                  .HasMaxLength(100);

            entity.Property(e => e.Phone)
                  .HasMaxLength(20);

            entity.Property(e => e.Address)
                  .HasMaxLength(200);
        }
    }
}