namespace TodoProject.Models
{
    public class UserResponseModel
    {
        public int Id { get; set; }

        public string CompleteName { get; set; }

        public string Email { get; set; }

        public bool IsAdmin { get; set; }
    }
}
