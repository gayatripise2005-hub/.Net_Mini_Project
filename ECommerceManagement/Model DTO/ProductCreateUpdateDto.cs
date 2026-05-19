using ECommerceManagement.Entity;

namespace ECommerceManagement.Model_DTO
{
    public class ProductCreateUpdateDto : BaseEntity
    {
        public string Name { get; set; }    
        public string CategoryName { get; set; }
        public IFormFile[] Images { get; set; }
        public decimal Price { get; set; }
        
    }
}
