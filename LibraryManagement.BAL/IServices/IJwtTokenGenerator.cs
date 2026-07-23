using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BAL.IServices
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}
