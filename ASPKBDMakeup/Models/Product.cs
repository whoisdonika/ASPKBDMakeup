namespace ASPKBDMakeup.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int BrandId { get; set; }
        public Brand Brands { get; set; }
        public string Image {  get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int ProductTypeId { get; set; }
        public ProductType ProductTypes { get; set; }
        public int CategoryId { get; set; }
        public Category Categories { get; set; }
        public decimal Quantity { get; set; }
        public string MeasuringUnit { get; set; }
        public DateTime ExpiresAfter { get; set; }
        public decimal PromotionPercent { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime RegisteredOn { get; set; }
        public ICollection<Order> Orders { get; set; }

    }
}
