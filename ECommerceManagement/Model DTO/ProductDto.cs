namespace ECommerceManagement.Model_DTO
{
    public class ProductDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public List<string>? Image { get; set; }
    }
}
