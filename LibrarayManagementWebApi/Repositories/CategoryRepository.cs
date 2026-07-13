
using LibrarayManagementWebApi.Data;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Models;

namespace LibrarayManagementWebApi.Repositories
{
    public class CategoryRepository : GeneraicRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(LiraryManagementWebApiContext context)
            : base(context)
        {
        }
    }
}
