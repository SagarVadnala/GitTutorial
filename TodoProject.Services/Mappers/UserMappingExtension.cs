using TodoProject.Domain;
using TodoProject.Models;

namespace TodoProject.Services.Mappers
{
    public static class UserMappingExtension
    {

        public static UserResponseModel ToUser(this User user)
        {
            return new UserResponseModel
            {
                CompleteName = user.FullName,
                Id = user.Id,
                IsAdmin = user.IsAdmin,
                Email = user.UserName,
            };
        }
    }
}
