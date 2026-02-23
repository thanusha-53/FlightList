using System;
using System.ComponentModel.DataAnnotations;

namespace Flights.Models
{
    public class Flight
    {
        // Primary Key
        public int FlightId { get; set; }

        [Required(ErrorMessage = "Please enter a flight number.")]
        [Display(Name = "Flight Number")]
        public string FlightNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select departure city.")]
        [Display(Name = "From")]
        public string FromCity { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select arrival city.")]
        [Display(Name = "To")]
        public string ToCity { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter departure date.")]
        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "Please enter ticket price.")]
        [Range(1, 100000, ErrorMessage = "Price must be greater than 0.")]
        [DataType(DataType.Currency)]
        public decimal? Price { get; set; }
    }
}