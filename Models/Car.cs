using System.ComponentModel.DataAnnotations;

namespace DriveNow.Models;

public class Car
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter a registration number.")]
    [StringLength(20, MinimumLength = 5, ErrorMessage = "Registration number must contain 5 to 20 characters.")]
    public string RegistrationNumber { get; set; } = "";

    [Required(ErrorMessage = "Enter the make.")]
    [StringLength(50, ErrorMessage = "Make cannot exceed 50 characters.")]
    public string Make { get; set; } = "";

    [Required(ErrorMessage = "Enter the model.")]
    [StringLength(50, ErrorMessage = "Model cannot exceed 50 characters.")]
    public string Model { get; set; } = "";

    [Range(1990, 2035, ErrorMessage = "Year must be between 1990 and 2035.")]
    public int Year { get; set; } = DateTime.Today.Year;

    [Range(typeof(decimal), "1", "1000", ErrorMessage = "Daily rate must be between 1 and 1000.")]
    public decimal DailyRate { get; set; } = 50;

    public bool Available { get; set; } = true;

    [Required(ErrorMessage = "Enter the fuel type.")]
    [StringLength(20, ErrorMessage = "Fuel type cannot exceed 20 characters.")]
    public string FuelType { get; set; } = "";
}
