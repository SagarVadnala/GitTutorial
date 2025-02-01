using TodoProject.Models;

namespace TodoProject.Services.Contracts
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoResponse>> GetAllTodosAsync();
    }
}
