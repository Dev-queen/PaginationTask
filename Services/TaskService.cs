using WebApplication6.Models;
using WebApplication6.Repo.Interfaces;
using WebApplication6.Services.Interfaces;

namespace WebApplication6.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepo _repo;

        public TaskService(ITaskRepo repo)
        {
            _repo = repo;
        }

        public TaskItem CreateTask(TaskItem task)
        {
            return _repo.CreateTask(task);
        }

        // Required by the assignment: accepts TaskFilterParams, returns PagedResult<TaskItem>
        public PagedResult<TaskItem> GetAll(TaskFilterParams param)
        {
            return _repo.GetAll(param);
        }
    }
}