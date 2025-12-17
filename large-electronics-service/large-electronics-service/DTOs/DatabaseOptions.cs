namespace large_electronics_service.Configurations;

public class DatabaseOptions
{
    public string Provider { get; set; } = "postgres";
    public string? Host { get; set; }
    public int Port { get; set; }
    public string? Name { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
}