
using LibrarayManagementWebApi.Data;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Models;

namespace LibrarayManagementWebApi.Repositories
{
    public class PublisherRepository : GeneraicRepository<Publisher>, IPublisherRepository
    {
        public PublisherRepository(LiraryManagementWebApiContext context)
            : base(context)
        {
        }
    }
}