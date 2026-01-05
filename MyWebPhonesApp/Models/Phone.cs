namespace MyWebPhonesApp.Models
{
    public class Phone
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public int StockQuantity { get; set; }
        public bool IsAvailable { get; set; } = true;
        public int CategoryId { get; set; }
        public int BrandId { get; set; }
        public string Color { get; set; } = string.Empty;
        public int StorageGB { get; set; }
        public decimal ScreenSize { get; set; }

        public Brand Brand { get; set; } = null!;
        public Category Category { get; set; } = null!;
    }
}
