namespace WebApplication1.Models
{
    public class ProductsFilter
    {
        public string? Term { get; set; }
        public decimal? MinPrice { get; set; }
        public int Page { get; set; }
    }
}
