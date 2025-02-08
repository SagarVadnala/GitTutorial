using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoProject.Models;

namespace TodoProject.Services.Contracts
{
    public interface IUserService
    {

        Task<UserResponseModel> GetUser(string userName, string password);
    }
}
