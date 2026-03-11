using System.ComponentModel.DataAnnotations;

namespace cPointWebService.DTOs.Account
{
    public class RegisterDto
    {
        [Required]
        [StringLength(15, MinimumLength = 3, ErrorMessage = "First name must be at least {2}, and maximum {1} characters")]
        public string FirstName { get; set; }
        [Required]
        [StringLength(15, MinimumLength = 3, ErrorMessage = "Last name must be at least {2}, and maximum {1} characters")]
        public string LastName { get; set; }
        [Required]
        [StringLength(15, MinimumLength = 3, ErrorMessage = "User name must be at least {2}, and maximum {1} characters")]
        public string UserName { get; set; }
        [Required]
        //[RegularExpression("^[\\w-\\.]+@([\\w-]+\\.)+[\\w-]{2,4}$", ErrorMessage = "Invalid email address")]
        public string Email { get; set; }
        [Required]
        [StringLength(15, MinimumLength = 6, ErrorMessage = "Password must be at least {6}, and maximum {15} characters")]
        public string Password { get; set; }

        [Required]
        public string DepartmentId { get; set; }

        [Required]
        public string RoleId { get; set; }

        [Required]
        public string DesignationId { get; set; }

        [Required]
        public string ModuleId { get; set; }

        [Required]
        public string BranchId { get; set; }

        [Required]
        public int IsAdUser { get; set; }

        public string AUTH_STATUS_ID { get; set; }

        public string MAKE_BY { get; set; }

        public DateTime MAKE_DT { get; set; }

        public string AUTH_1ST_BY { get; set; }

        public string AUTH_2ND_BY { get; set; }

        public DateTime AUTH_1ST_DT { get; set; }

        public DateTime AUTH_2ND_DT { get; set; }

    }
}
