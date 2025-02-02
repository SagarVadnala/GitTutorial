using TodoProject.Domain;

namespace TodoProject.Repositories.Repositories.Contracts
{
    public interface ITodoRepository
    {
        Task<bool> AddTodosAsync(Todos todos);

        Task<IEnumerable<Todos>> GetAllTodosAsync();

        Task<IEnumerable<Todos>> GetAllTodosAsync(string todoName);

        Task<bool> DeleteTodosAsync(int todoId);

    }
}
