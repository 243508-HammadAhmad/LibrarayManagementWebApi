using DAL.Data;
using DAL.Interfaces;
using DAL.Interfaces.Generaic;

using DAL.Models;

namespace DAL.Repositories
{
    public class CategoryRepository : GeneraicRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(APPDbContext context)
            : base(context)
        {
        }
    }
}
