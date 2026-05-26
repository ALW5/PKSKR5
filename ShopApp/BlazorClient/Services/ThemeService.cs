namespace BlazorClient.Services;

public class ThemeService
{
    public bool IsDarkMode { get; private set; } = false;

    public event Action? OnThemeChanged;

    public void Toggle()
    {
        IsDarkMode = !IsDarkMode;
        OnThemeChanged?.Invoke();
    }

    public string ThemeClass => IsDarkMode ? "theme-dark" : "theme-light";
    public string ToggleIcon => IsDarkMode ? "☀️" : "🌙";
    public string ToggleLabel => IsDarkMode ? "Светлая тема" : "Тёмная тема";
}
