using Microsoft.AspNetCore.Mvc;
using TaskManagementApi.Models;
using TaskManagementApi.Services;

namespace TaskManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public ActionResult<List<Models.Task>> GetAll()
        {
            var tasks = _taskService.GetAllTasks();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public ActionResult<Models.Task> GetById(int id)
        {
            var task = _taskService.GetTaskById(id);
            
            if (task == null)
            {
                return NotFound($"Task with ID {id} not found.");
            }

            return Ok(task);
        }

        [HttpPost]
        public ActionResult<Models.Task> Create([FromBody] Models.Task task)
        {
            var (success, createdTask, errors) = _taskService.CreateTask(task);

            if (!success)
            {
                return BadRequest(new { errors });
            }

            return CreatedAtAction(
                nameof(GetById), 
                new { id = createdTask!.Id }, 
                createdTask
            );
        }

        [HttpPut("{id}")]
        public ActionResult<Models.Task> Update(int id, [FromBody] Models.Task task)
        {
            if (id != task.Id)
            {
                return BadRequest("Task ID in URL doesn't match task ID in body.");
            }

            var (success, updatedTask, errors) = _taskService.UpdateTask(task);

            if (!success)
            {
                if (errors.Exists(e => e.Contains("not found")))
                {
                    return NotFound(new { errors });
                }
                return BadRequest(new { errors });
            }

            return Ok(updatedTask);
        }
    }
}