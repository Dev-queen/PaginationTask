using WebApplication6.Models;

namespace WebApplication6.Repo.Interfaces
{
    public interface ITaskRepo
    {
        public TaskItem CreateTask(TaskItem task);
        public PagedResult<TaskItem> GetAll(TaskFilterParams param);
    }
}