using WebApplication6.Models;

namespace WebApplication6.Services.Interfaces
{
    public interface ITaskService
    {
        public TaskItem CreateTask(TaskItem task);
        public PagedResult<TaskItem> GetAll(TaskFilterParams param);
    }
}