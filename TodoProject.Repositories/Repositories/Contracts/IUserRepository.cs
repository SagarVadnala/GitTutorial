using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoProject.Domain;

namespace TodoProject.Repositories.Repositories.Contracts
{
    public interface IUserRepository
    {
         Task<User> GetUserDetailsAsync(string userName, string password);

    }
}
