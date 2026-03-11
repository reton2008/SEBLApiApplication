using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace UserManagement.Models
{
    public class Users : IdentityUser
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }

        public int IsAdUser { get; set; }

        public string MakeBy { get; set; }

        public DateTime Createdate { get; set; } = DateTime.Now;

        public string AUTH_STATUS_ID { get; set; }

        public string MAKE_BY { get; set; }

        public DateTime MAKE_DT { get; set; }

        public string AUTH_1ST_BY { get; set; }

        public string AUTH_2ND_BY { get; set; }

        public DateTime AUTH_1ST_DT { get; set; }

        public DateTime AUTH_2ND_DT { get; set; }
    }
}
