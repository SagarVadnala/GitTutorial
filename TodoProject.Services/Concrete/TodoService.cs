using TodoProject.Models;
using TodoProject.Repositories.Repositories.Contracts;
using TodoProject.Services.Contracts;
using TodoProject.Services.Mappers;

namespace TodoProject.Services.Concrete
{
    public class TodoService : ITodoService
    {

        private readonly ITodoRepository _todoRepository;
        private readonly IUserRepository _userRepository;

        public TodoService(ITodoRepository todoRepository,
            IUserRepository userRepository)
        {
            _todoRepository = todoRepository;
            _userRepository = userRepository;
        }

        public Task<bool> AddTodosAsync(TodoRequest todos)
        {
            var domainTodos = todos.ToTodos();  // request into domain model
            return _todoRepository.AddTodosAsync(domainTodos);
        }

        public async Task<bool> DeleteTodosAsync(int todoId)
        {
            return await _todoRepository.DeleteTodosAsync(todoId);
        }

        public async Task<IEnumerable<TodoResponse>> GetAllTodosAsync()
        {
            var todos = await _todoRepository.GetAllTodosAsync();

            // return todos.ToTodoResponses();
            return todos.ToTodoResponsesLinq();
        }

        public async Task<IEnumerable<TodoResponse>> GetAllTodosAsync(string name)
        {
            var todos = await _todoRepository.GetAllTodosAsync(name);
            return todos.ToTodoResponsesLinq();
        }
    }
}
