using System;
using TodoProject.Domain;
using TodoProject.Models;

namespace TodoProject.Services.Mappers
{
    public static class TodoMappingExtension
    {
        public static IEnumerable<TodoResponse> ToTodoResponses(
            this IEnumerable<Todos> todos)
        {
            List<TodoResponse> todoList
                 = new List<TodoResponse>();

            if (todos.Any())
            {
                foreach (var todo in todos)
                {
                    TodoResponse response
                         = new TodoResponse()
                         {
                             CreatedDate = todo.CreatedDate,
                             IsCompleted = todo.IsCompleted,
                             TodoId = todo.TodoId,
                             TodoName = todo.TodoName,
                         };

                    todoList.Add(response);
                }
            }

            return todoList;
        }
        public static IEnumerable<TodoResponse> ToTodoResponsesLinq(
            this IEnumerable<Todos> todos)
        {
            return todos.Select(x => x.ToTodoResponsesLinq());
        }

        public static TodoResponse ToTodoResponsesLinq(
            this Todos todos)
        {
            return new TodoResponse
            {
                CreatedDate = todos.CreatedDate,
                IsCompleted = todos.IsCompleted,
                TodoId = todos.TodoId,
                TodoName = todos.TodoName,
            };
        }


        public static Todos ToTodos(this TodoRequest todoRequest)
        {
            return new Todos
            {
                TodoName = todoRequest.TodoName,
                IsCompleted = todoRequest.IsCompleted
            };
        }

    }
}
