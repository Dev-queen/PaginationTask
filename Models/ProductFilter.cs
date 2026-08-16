namespace WebApplication6.Models
{
    public class ProductFilter: PaginationParam
    {
        public string? Search { get; set; }
        public double? Price { get; set; }
        public bool? IsAvailable { get; set; }

        public string? SortBy { get; set; }
        public string? Order { get; set; } = "asc";
    }
}
