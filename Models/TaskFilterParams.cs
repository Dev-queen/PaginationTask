namespace WebApplication6.Models
{
    // Inherits Page / PageSize (capped at 100) from the existing PaginationParam class,
    // so we don't duplicate that logic here.
    public class TaskFilterParams : PaginationParam
    {
        public string? Search { get; set; }
        public bool? IsCompleted { get; set; }

        public string? SortBy { get; set; }
        public string? Order { get; set; } = "asc";

        // Bonus: date range filters
        public DateTime? CreatedAfter { get; set; }
        public DateTime? CreatedBefore { get; set; }
    }
}