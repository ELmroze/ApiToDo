using ApiToDo.Entities;
using ApiToDo.Models;
using ApiToDo.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiToDo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ToDoController : Controller
    {
        private readonly ILogger<ToDoController> _logger;
        private readonly IToDoService _toDoService;
        public ToDoController(ILogger<ToDoController> logger, IToDoService toDoService)
        {
            _logger = logger;
            _toDoService = toDoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var toDos = await _toDoService.GetAllAsync();
            return Ok(toDos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var toDo = await _toDoService.GetByIdAsync(id);
            if (toDo == null)
            {
                return NotFound();
            }
            return Ok(toDo);
        }

        [HttpGet("today")]
        public async Task<IActionResult> GetByTodayAsync()
        {
            var toDos = await _toDoService.GetByTodayAsync();
            return Ok(toDos);
        }

        [HttpGet("nextday")]
        public async Task<IActionResult> GetByNextDayAsync()
        {
            var toDos = await _toDoService.GetByNextDayAsync();
            return Ok(toDos);
        }

        [HttpGet("week")]
        public async Task<IActionResult> GetByWeekAsync()
        {
            var toDos = await _toDoService.GetByWeekAsync();
            return Ok(toDos);
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ToDoDto toDoDto)
        {
            var createdToDo = await _toDoService.CreateAsync(toDoDto);
            return Created($"ToDo/{createdToDo.Id}",createdToDo);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAsync([FromBody] ToDo toDo)
        {
            if (!await _toDoService.CheckIfExist(toDo.Id))
            {
                return NotFound();
            }
            await _toDoService.UpdateAsync(toDo);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            if (!await _toDoService.CheckIfExist(id))
            {
                return NotFound();
            }
            await _toDoService.DeleteAsync(id);
            return NoContent();
        }
        [HttpPatch("{id}/percentComplete")]
        public async Task<IActionResult> PatchPercentCompleteAsync(int id, [FromBody] int percentComplete)
        {
            if(percentComplete < 0 || percentComplete > 100)
            {
                return BadRequest("PercentComplete must be between 0 and 100.");
            }
            if (!await _toDoService.CheckIfExist(id))
            {
                return NotFound();
            }
            await _toDoService.PatchPercentCompleteAsync(id, percentComplete);
            return NoContent();
        }
        [HttpPatch("{id}/done")]
        public async Task<IActionResult> PatchDoneAsync(int id)
        {
            if (!await _toDoService.CheckIfExist(id))
            {
                return NotFound();
            }
            await _toDoService.PatchDoneAsync(id);
            return NoContent();
        }
    }
}
