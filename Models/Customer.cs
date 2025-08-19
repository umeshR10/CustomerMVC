using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;

namespace CustomerMVC.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        [Required, StringLength(100, MinimumLength = 2)]
        public string CustomerName { get; set; }

        [Required, RegularExpression(@"^(\+91)?[0-9]{10}$", ErrorMessage = "Invalid mobile no.")]
        public string MobileNo { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Range(18, 49)]
        public int Age { get; set; }

        [Required]
        public int CountryId { get; set; }
        [Required]
        public int StateId { get; set; }
        [Required]
        public int CityId { get; set; }

        // For displaying names (not stored directly)
        public string? CountryName { get; set; }
        public string? StateName { get; set; }
        public string? CityName { get; set; }
    }
}
