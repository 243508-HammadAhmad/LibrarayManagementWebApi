using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Data
{
    public partial class APPDbContext : DbContext, IAppDbContext
    {
        public APPDbContext()
        {
        }

        public APPDbContext(DbContextOptions<APPDbContext> options)
            : base(options)
        {
        }

        public DbSet<T> GetDbSet<T>() where T : class
        {
            return Set<T>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(APPDbContext).Assembly);

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}