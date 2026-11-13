namespace juan.ViewModels.Shared
{
    public class PaginationVM
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string Action { get; set; } = "Index";
        public string Controller { get; set; } = "Product";
        public string? Area { get; set; }
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
    }
}
