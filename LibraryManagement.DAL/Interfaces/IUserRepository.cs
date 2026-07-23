using DAL.Interfaces.Generaic;
using DAL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Interfaces
{
    public interface IUserRepository:IGeneraicWriteRepository<User>
    {

        Task<User?> GetByNameAsync(string name);
        Task<User?> GetByEmailAsync(string email);


    }
}
