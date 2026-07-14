using DAL.Data;
using DAL.Interfaces;
using DAL.Interfaces.Generaic;

using DAL.Models;

namespace DAL.Repositories
{
    public class PublisherRepository : GeneraicRepository<Publisher>, IPublisherRepository
    {
        public PublisherRepository(APPDbContext context)
            : base(context)
        {
        }
    }
}