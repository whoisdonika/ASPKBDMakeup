namespace ASPKBDMakeup.Models
{
    public class Brand
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Logo { get; set; }
        public DateTime RegisteredOn { get; set; }
        public ICollection<Product> Products { get; set; }

    }
}
