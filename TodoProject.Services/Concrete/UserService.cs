using TodoProject.Models;
using TodoProject.Repositories.Repositories.Contracts;
using TodoProject.Services.Contracts;
using TodoProject.Services.Mappers;

namespace TodoProject.Services.Concrete
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }


        public async Task<UserResponseModel> GetUser(string userName, string password)
        {
            var userDetails = await _userRepository.GetUserDetailsAsync(userName, password);

            if (userDetails == null)
            {
                throw new Exception("Invalid Credentials passed");
            }
            return userDetails.ToUser();
        }
    }
}
