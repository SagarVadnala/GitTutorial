
using Microsoft.AspNetCore.Mvc;
using TodoProject.Services.Contracts;

// Data Transfer Object (DTOs)

namespace TodoProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

       


        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var response = await _todoService.GetAllTodosAsync();
            return Ok(response);
        }

        [HttpPost]
        public IActionResult Post()
        {
          

            return Ok();
        }

        [HttpDelete]
        public IActionResult Delete()
        {
            return Ok();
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