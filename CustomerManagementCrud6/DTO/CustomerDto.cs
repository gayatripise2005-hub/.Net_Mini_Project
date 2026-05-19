using System.ComponentModel.DataAnnotations;

namespace CustomerManagementCrud6.DTO
{
    public class CustomerDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string City { get; set; }
    }
}
