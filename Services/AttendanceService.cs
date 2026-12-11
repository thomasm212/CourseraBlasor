using System.Text.Json;
using EventEaseApp.Models;

namespace EventEaseApp.Services;

/// <summary>
/// Tracks who is registered for each event and who has actually attended
/// (checked in). Data is persisted in the browser's localStorage.
/// </summary>
/// <remarks>
/// Logs IDs only, never attendee names or emails, to keep personal data out of the console.
/// </remarks>
public class AttendanceService(BrowserStorage storage, ILogger<AttendanceService> logger)
{
    private const string StorageKey = "eventease.attendance";
    private List<Attendee> attendees = new();

    public event Action? OnChange;

    public IReadOnlyList<Attendee> GetAttendees(int eventId) =>
        attendees.Where(a => a.EventId == eventId).OrderBy(a => a.Name).ToList();

    public int RegisteredCount(int eventId) => attendees.Count(a => a.EventId == eventId);

    public int CheckedInCount(int eventId) => attendees.Count(a => a.EventId == eventId && a.CheckedIn);

    /// <summary>Share of registered attendees who checked in, from 0 to 1.</summary>
    public double AttendanceRate(int eventId)
    {
        var registered = RegisteredCount(eventId);
        return registered == 0 ? 0 : (double)CheckedInCount(eventId) / registered;
    }

    public bool IsRegistered(int eventId, string email) =>
        attendees.Any(a => a.EventId == eventId && SameEmail(a.Email, email));

    /// <summary>Number of events the given email is registered for.</summary>
    public int RegistrationCountFor(string email) =>
        attendees.Where(a => SameEmail(a.Email, email)).Select(a => a.EventId).Distinct().Count();

    private static bool SameEmail(string a, string b) =>
        string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

    /// <summary>Registers an attendee. Returns false if the email is already registered for the event.</summary>
    public async Task<bool> RegisterAsync(int eventId, string name, string email)
    {
        if (IsRegistered(eventId, email))
        {
            logger.LogWarning("Registration rejected for event {EventId}: email is already registered", eventId);
            return false;
        }

        var attendee = new Attendee { EventId = eventId, Name = name.Trim(), Email = email.Trim() };
        attendees.Add(attendee);
        logger.LogInformation("Attendee {AttendeeId} registered for event {EventId} ({Count} registered)",
            attendee.Id, eventId, RegisteredCount(eventId));
        await SaveAsync();
        return true;
    }

    public async Task SetCheckedInAsync(Guid attendeeId, bool checkedIn)
    {
        var attendee = attendees.FirstOrDefault(a => a.Id == attendeeId);
        if (attendee is null)
        {
            logger.LogWarning("Check-in change ignored: attendee {AttendeeId} not found", attendeeId);
            return;
        }

        attendee.CheckedInAt = checkedIn ? DateTime.Now : null;
        logger.LogInformation("Attendee {AttendeeId} {Action} for event {EventId} ({CheckedIn}/{Registered} checked in)",
            attendeeId, checkedIn ? "checked in" : "check-in undone", attendee.EventId,
            CheckedInCount(attendee.EventId), RegisteredCount(attendee.EventId));
        await SaveAsync();
    }

    public async Task RemoveAsync(Guid attendeeId)
    {
        if (attendees.RemoveAll(a => a.Id == attendeeId) > 0)
        {
            logger.LogInformation("Attendee {AttendeeId} removed", attendeeId);
            await SaveAsync();
        }
        else
        {
            logger.LogWarning("Remove ignored: attendee {AttendeeId} not found", attendeeId);
        }
    }

    public async Task InitializeAsync()
    {
        var json = await storage.GetAsync(StorageArea.Local, StorageKey);
        if (string.IsNullOrEmpty(json))
        {
            logger.LogDebug("No stored attendance data found");
            return;
        }

        try
        {
            attendees = JsonSerializer.Deserialize<List<Attendee>>(json) ?? new();
            logger.LogInformation("Loaded {Count} attendees from storage", attendees.Count);
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "Stored attendance data is invalid and was discarded");
            attendees = new();
        }
    }

    private async Task SaveAsync()
    {
        await storage.SetAsync(StorageArea.Local, StorageKey, JsonSerializer.Serialize(attendees));
        logger.LogDebug("Saved {Count} attendees to storage", attendees.Count);
        OnChange?.Invoke();
    }
}
