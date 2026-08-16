using Microsoft.AspNetCore.Mvc;
using WebApplication6.Models;
using WebApplication6.Services.Interfaces;

namespace WebApplication6.Controllers
{
    [ApiController]
    [Route("/api/tasks")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost]
        public ActionResult CreateTask(TaskItem newTask)
        {
            return Ok(_taskService.CreateTask(newTask));
        }

        // GET /api/tasks?search=meeting&isCompleted=false&page=1&pageSize=5&sortBy=title
        [HttpGet]
        public ActionResult<PagedResult<TaskItem>> GetAll([FromQuery] TaskFilterParams param)
        {
            return Ok(_taskService.GetAll(param));
        }
    }
}