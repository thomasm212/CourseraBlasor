using System.Text.Json;

namespace EventEaseApp.Services;

/// <summary>
/// Tracks who the current user is. The state is persisted in sessionStorage,
/// so it survives page reloads but ends when the browser tab is closed.
/// Event registrations live in <see cref="AttendanceService"/>.
/// </summary>
public class UserSessionService(BrowserStorage storage, ILogger<UserSessionService> logger)
{
    private const string StorageKey = "eventease.session";

    public string? UserName { get; private set; }
    public string? Email { get; private set; }
    public DateTime SessionStarted { get; private set; } = DateTime.Now;

    public bool IsIdentified => !string.IsNullOrWhiteSpace(Email);

    public event Action? OnChange;

    /// <summary>
    /// Identifies the session user. Only the first call takes effect, so
    /// registering additional attendees does not change who is signed in.
    /// </summary>
    public async Task IdentifyAsync(string userName, string email)
    {
        if (IsIdentified)
        {
            logger.LogDebug("Session already identified; keeping current user");
            return;
        }

        UserName = userName.Trim();
        Email = email.Trim();
        logger.LogInformation("Session user identified (session started {SessionStarted:O})", SessionStarted);
        await SaveAsync();
    }

    public async Task EndSessionAsync()
    {
        var duration = DateTime.Now - SessionStarted;
        UserName = null;
        Email = null;
        SessionStarted = DateTime.Now;
        await storage.RemoveAsync(StorageArea.Session, StorageKey);
        logger.LogInformation("Session ended after {Duration:hh\\:mm\\:ss}", duration);
        OnChange?.Invoke();
    }

    public async Task InitializeAsync()
    {
        var json = await storage.GetAsync(StorageArea.Session, StorageKey);
        if (string.IsNullOrEmpty(json))
        {
            logger.LogInformation("New session started");
            return;
        }

        try
        {
            if (JsonSerializer.Deserialize<SessionState>(json) is { } state)
            {
                UserName = state.UserName;
                Email = state.Email;
                SessionStarted = state.SessionStarted;
                logger.LogInformation("Session restored (started {SessionStarted:O}, identified: {IsIdentified})",
                    SessionStarted, IsIdentified);
            }
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "Stored session data is invalid; starting a new session");
        }
    }

    private async Task SaveAsync()
    {
        var state = new SessionState(UserName, Email, SessionStarted);
        await storage.SetAsync(StorageArea.Session, StorageKey, JsonSerializer.Serialize(state));
        OnChange?.Invoke();
    }

    private sealed record SessionState(string? UserName, string? Email, DateTime SessionStarted);
}
