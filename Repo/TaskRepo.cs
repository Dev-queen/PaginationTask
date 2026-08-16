using WebApplication6.Models;
using WebApplication6.Repo.Interfaces;

namespace WebApplication6.Repo
{
    public class TaskRepo : ITaskRepo
    {
        private List<TaskItem> _tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "Team meeting notes", IsCompleted = false, CreatedAt = DateTime.UtcNow.AddDays(-10) },
            new TaskItem { Id = 2, Title = "Buy groceries", IsCompleted = true, CreatedAt = DateTime.UtcNow.AddDays(-8) },
            new TaskItem { Id = 3, Title = "Plan sprint meeting", IsCompleted = false, CreatedAt = DateTime.UtcNow.AddDays(-6) },
            new TaskItem { Id = 4, Title = "Fix login bug", IsCompleted = true, CreatedAt = DateTime.UtcNow.AddDays(-4) },
            new TaskItem { Id = 5, Title = "Write assignment report", IsCompleted = false, CreatedAt = DateTime.UtcNow.AddDays(-2) },
            new TaskItem { Id = 6, Title = "Client meeting follow-up", IsCompleted = false, CreatedAt = DateTime.UtcNow.AddDays(-1) },
        };

        private int _nextId = 7;

        public TaskItem CreateTask(TaskItem task)
        {
            task.Id = _nextId++;
            if (task.CreatedAt == default)
            {
                task.CreatedAt = DateTime.UtcNow;
            }

            _tasks.Add(task);

            return task;
        }

        public PagedResult<TaskItem> GetAll(TaskFilterParams param)
        {
            IEnumerable<TaskItem> tasks = _tasks;

            if (!string.IsNullOrEmpty(param.Search))
            {
                tasks = tasks.Where(t => t.Title.Contains(param.Search, StringComparison.OrdinalIgnoreCase));
            }

            if (param.IsCompleted.HasValue)
            {
                tasks = tasks.Where(t => t.IsCompleted == param.IsCompleted);
            }

            if (param.CreatedAfter.HasValue)
            {
                tasks = tasks.Where(t => t.CreatedAt >= param.CreatedAfter.Value);
            }

            if (param.CreatedBefore.HasValue)
            {
                tasks = tasks.Where(t => t.CreatedAt <= param.CreatedBefore.Value);
            }

            // Whitelist: only these keys are valid sortBy values. Anything else
            // (missing, blank, or unrecognized) falls back to the default ("CreatedAt").
            var allowedSort = new Dictionary<string, Func<TaskItem, object>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Title"] = t => t.Title,
                ["IsCompleted"] = t => t.IsCompleted,
                ["CreatedAt"] = t => t.CreatedAt
            };

            var sortKey = (!string.IsNullOrEmpty(param.SortBy) && allowedSort.ContainsKey(param.SortBy))
                ? param.SortBy
                : "CreatedAt";

            var keySelector = allowedSort[sortKey];

            tasks = param.Order == "desc"
                ? tasks.OrderByDescending(keySelector)
                : tasks.OrderBy(keySelector);

            // Total must reflect the FILTERED set, not the whole table,
            // and must be computed BEFORE paging (Skip/Take) is applied.
            var totalCount = tasks.Count();

            tasks = tasks.Skip((param.Page - 1) * param.PageSize).Take(param.PageSize);

            return new PagedResult<TaskItem>
            {
                Data = tasks.ToList(),
                Page = param.Page,
                PageSize = param.PageSize,
                TotalCount = totalCount
            };
        }
    }
}