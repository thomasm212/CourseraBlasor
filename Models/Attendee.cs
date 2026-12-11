using System.Text.Json.Serialization;

namespace EventEaseApp.Models;

public class Attendee
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int EventId { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime RegisteredAt { get; set; } = DateTime.Now;
    public DateTime? CheckedInAt { get; set; }

    [JsonIgnore]
    public bool CheckedIn => CheckedInAt is not null;
}
