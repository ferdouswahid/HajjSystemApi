using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HajjSystemApi.Model
{
    [Table("user_registration")]
    public class UserRegistration
    {
        [Required]
        [Key]
        public int id { get; set; }

        [Required]
        public string name { get; set; }

        [Required]
        [EmailAddress]
        public string email { get; set; }

    }
}
