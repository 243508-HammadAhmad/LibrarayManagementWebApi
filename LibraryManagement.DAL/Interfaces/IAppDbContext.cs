using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<T> GetDbSet<T>() where T : class;



    }
}
