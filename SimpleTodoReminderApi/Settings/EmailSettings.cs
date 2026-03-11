namespace SimpleTodoReminderApi.Settings;

public class EmailSettings
{
    public bool UseConsoleOnly { get; set; }
    public string Host { get; set; } = "";
    public int Port { get; set; }
    public string SenderEmail { get; set; } = "";
    public string Password { get; set; } = "";
}