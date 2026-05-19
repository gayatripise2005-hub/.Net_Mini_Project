using System.ComponentModel.DataAnnotations;

namespace ECommerceManagement.Entity
{
    public class BaseEntity
    {
        [Key]
        public long Id { get; set; } 
    }
}
