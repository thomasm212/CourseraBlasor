using EventEaseApp.Models;

namespace EventEaseApp.Services;

/// <summary>
/// In-memory store of events. Events created at runtime are lost on reload.
/// </summary>
public class EventService(ILogger<EventService> logger)
{
    private readonly List<Event> events =
    [
        new Event { Id = 1, Name = "Company Party", Date = new DateTime(2026, 1, 15), Location = "Copenhagen" },
        new Event { Id = 2, Name = "Conference", Date = new DateTime(2026, 2, 10), Location = "Aarhus" },
        new Event { Id = 3, Name = "Wedding Fair", Date = new DateTime(2026, 3, 5), Location = "Odense" }
    ];

    public IReadOnlyList<Event> Events => events;

    public Event? GetById(int id) => events.FirstOrDefault(e => e.Id == id);

    /// <summary>Adds the event, assigning it the next free ID.</summary>
    public Event Add(Event newEvent)
    {
        newEvent.Id = events.Count == 0 ? 1 : events.Max(e => e.Id) + 1;
        events.Add(newEvent);
        logger.LogInformation("Event {EventId} '{EventName}' created for {Date:yyyy-MM-dd} in {Location}",
            newEvent.Id, newEvent.Name, newEvent.Date, newEvent.Location);
        return newEvent;
    }
}
