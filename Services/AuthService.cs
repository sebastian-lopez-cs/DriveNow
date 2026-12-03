namespace DriveNow.Services;

public class AuthService
{
    public string? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser is not null;

    public event Action? OnChange;

    public bool Login(string? username, string? password)
    {
        bool validCredentials =
            string.Equals(username?.Trim(), "staff", StringComparison.OrdinalIgnoreCase)
            && password == "DriveNow123!";

        if (!validCredentials)
            return false;

        CurrentUser = "staff";
        OnChange?.Invoke();

        return true;
    }

    public void Logout()
    {
        CurrentUser = null;
        OnChange?.Invoke();
    }
}
