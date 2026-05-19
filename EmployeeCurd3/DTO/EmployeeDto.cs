using System.ComponentModel.DataAnnotations;

namespace EmployeeCurd3.DTO
{
    public class EmployeeDto
    {
        //[Required]
        public string Name { get; set; }

        //[Required]
        public string Department { get; set; }

        //[Range(1000, 100000)]
        public decimal Salary { get; set; }
    }
}
