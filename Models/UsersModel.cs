using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class UsersModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MinLength(6)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        public string Contact { get; set; }

        [Required]
        public string PostalCode { get; set; }

        [Required]
        public string Address { get; set; }

        public string? Status { get; set; }
        public string? AccountNumber  { get; set; }
        public float? Balance { get; set; }
    }
}

