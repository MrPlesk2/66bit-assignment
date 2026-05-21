namespace Core.Shared.DTOs
{
    public class PaginationParamsDto
    {
        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public int GetSkip() => (Page - 1) * PageSize;
    }
}
