namespace ECommerceManagement.Entity.Product
{
    public class Product : BaseEntity, ISoftDeleted 
    {
        public String Name { get; set; }
        public decimal Price { get; set; }
        public string CategoryName { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }


        // Navigation property
        public List<ProductImage> Images { get; set; }
    }
}
