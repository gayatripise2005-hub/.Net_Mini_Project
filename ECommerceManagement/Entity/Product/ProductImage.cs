using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ECommerceManagement.Entity.Product
{
    public class ProductImage : BaseEntity
    {
        public string ImagePath { get; set; }

        [ForeignKey("Product")]
        public long productId { get; set; }

        //navigation property
        [JsonIgnore]
        public Product Product { get; set; }

        public bool IsDeleted { get; set; }
    }
}
