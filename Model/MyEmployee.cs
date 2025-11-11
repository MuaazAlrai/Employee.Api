using System.ComponentModel.DataAnnotations;

namespace Employee.Api.Model
{
    public class MyEmployee
    
        {
            [Key]
            public int EmployeeId { get; set; }

            [Required]
            [MaxLength(50)]
            public string FirstName { get; set; }

            [Required]
            [MaxLength(50)]
            public string LastName { get; set; }

            [Required]
            [MaxLength(15)]
            public string ContactNo { get; set; }

            [Required]
            [MaxLength(50)]
            public string City { get; set; }

            [Required]
            [MaxLength(200)]
            public string Address { get; set; }
        }
    }

