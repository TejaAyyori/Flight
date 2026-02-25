using System.ComponentModel.DataAnnotations;

namespace Flight.Models
{
    public class FlightInfo
    {
        public int FlightId { get; set; }

        [Required(ErrorMessage = "Please enter flight number.")]
        public string FlightNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select departure city.")]
        public string FromCityId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select destination city.")]
        public string ToCityId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter date.")]
        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "Please enter price.")]
        [Range(1, 100000, ErrorMessage = "Price must be positive.")]
        public decimal? Price { get; set; }

        // Navigation properties (NO validation here)
        public City FromCity { get; set; } = null!;
        public City ToCity { get; set; } = null!;

        public string Slug =>
            FlightNumber.Replace(" ", "-").ToLower() + "-" +
            Date?.ToString("yyyyMMdd");
    }
}