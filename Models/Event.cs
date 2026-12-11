using System.ComponentModel.DataAnnotations;

namespace EventEaseApp.Models;

public class Event
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, ErrorMessage = "Name can be at most 100 characters.")]
    public string Name { get; set; } = "";

    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Location is required.")]
    [StringLength(100, ErrorMessage = "Location can be at most 100 characters.")]
    public string Location { get; set; } = "";
}
