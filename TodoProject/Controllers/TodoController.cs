
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoProject.Models;
using TodoProject.Services.Contracts;

// Data Transfer Object (DTOs)
// to test GIT creating Version 2 



namespace TodoProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }


        [HttpGet]
        [Route("getall")]
        public async Task<IActionResult> Get()
        {
            var response = await _todoService.GetAllTodosAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("getByName")]
        public async Task<IActionResult> GetTodosByName(string name)
        {
            var response = await _todoService.GetAllTodosAsync(name);
            if (response.Any())
            {
                return Ok(response);  // 200
            }
            return NotFound($"There are no todos exists in database with name is {name}"); // 404
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody]TodoRequest todoRequest)
        {
            // validation  - Pending

            var response = await _todoService.AddTodosAsync(todoRequest);

            if (response)
            {
                return Created("/api/Todos",response);  // 201
            }

            return BadRequest();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int todoId)
        {
            var response = await _todoService.DeleteTodosAsync(todoId);

            if (response)
            {
                return NoContent();
            }

            return BadRequest();
        }

        [HttpPut]
        public IActionResult Put()
        {
            return Ok();
        }

    }
}
/*
 *  C    --> CREATE     ----> HttpPost        -------- HTTP Verbs
 *  R    --> READ       ----> HttpGet
 *  U    --> UPDATE     ----> HttpPut
 *  D    --> DELETE     ----> HttpDelete
 * 
 * 
 * 
 */