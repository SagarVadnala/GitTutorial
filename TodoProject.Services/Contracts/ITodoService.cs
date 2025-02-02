using TodoProject.Models;

namespace TodoProject.Services.Contracts
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoResponse>> GetAllTodosAsync();

        Task<IEnumerable<TodoResponse>> GetAllTodosAsync(string name);

        Task<bool> AddTodosAsync(TodoRequest todos);

        Task<bool> DeleteTodosAsync(int todoId);
    }
}
