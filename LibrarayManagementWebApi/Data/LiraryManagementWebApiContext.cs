using LibrarayManagementWebApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace LibrarayManagementWebApi.Data
{
    public partial class LiraryManagementWebApiContext : DbContext
    {
        public LiraryManagementWebApiContext()
        {
        }

        public LiraryManagementWebApiContext(
            DbContextOptions<LiraryManagementWebApiContext> options)
            : base(options)
        {
        }

   
       //public virtual DbSet<Author> Authors { get; set; }
       // public virtual DbSet<Book> Books { get; set; }
       // public virtual DbSet<BorrowRecord> BorrowRecords { get; set; }
       // public virtual DbSet<Category> Categories { get; set; }
       // public virtual DbSet<Member> Members { get; set; }
       // public virtual DbSet<Publisher> Publishers { get; set; }

        // Generic Repository uses this
        public DbSet<T> GetDbSet<T>() where T : class
        {
            return Set<T>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var entityTypes = Assembly.GetExecutingAssembly()
        .GetTypes()
        .Where(t => t.IsClass && !t.IsAbstract
                 && t.Namespace == "Hospital_Management_System.Models");

            foreach (var type in entityTypes)
                modelBuilder.Entity(type);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LiraryManagementWebApiContext).Assembly);

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
