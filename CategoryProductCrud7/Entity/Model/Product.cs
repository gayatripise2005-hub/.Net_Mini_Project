using System.Text.Json.Serialization;

namespace CategoryProductCrud7.Entity.Model
{
    public class Product : BaseEntity
    {
            
        public string Name { get; set; }
        
        public decimal Price { get; set; }

        // FOREIGN KEY        
        public int CategoryId { get; set; }

        // NAVIGATION PROPERTY
        [JsonIgnore]
        public Category? Category { get; set; }

    }
}
