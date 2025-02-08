using Microsoft.EntityFrameworkCore;
using TodoProject.Domain;
using TodoProject.Repositories.Repositories.Contracts;

namespace TodoProject.Repositories.Repositories.Concrete
{
    public class UserRepository : IUserRepository
    {

        private readonly TodoDbContext _dbContext;

        public UserRepository(TodoDbContext todoDbContext)
        {
            _dbContext = todoDbContext;
        }


        public async Task<User> GetUserDetailsAsync(string userName, string password)
        {
           var userDetails = await _dbContext.Users.Where(
                            x => x.UserName == userName && x.Password == password && x.IsActive == true)
                .FirstOrDefaultAsync();

            return userDetails!;
        }
    }
}
