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
            IUserRepository userRepository )
        {
            _todoRepository = todoRepository;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<TodoResponse>> GetAllTodosAsync()
        {

            var todos = await _todoRepository.GetAllTodosAsync();

            // return todos.ToTodoResponses();

            return todos.ToTodoResponsesLinq();

        }
    }
}
