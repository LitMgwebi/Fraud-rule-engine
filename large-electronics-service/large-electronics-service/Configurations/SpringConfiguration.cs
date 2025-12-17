using large_electronics_service.DTOs;

namespace large_electronics_service.Configurations;

public static class SpringConfiguration
{
    public static async Task LoadAsync(
        IConfigurationBuilder config,
        string appName,
        string profile,
        string configServerUrl)
    {
        using var http = new HttpClient();

        var url = $"{configServerUrl}/{appName}/{profile}";
        var response = await http.GetFromJsonAsync<SpringConfigResponse>(url);

        var data = new Dictionary<string, string?>();

        foreach (var source in response!.PropertySources)
        {
            foreach (var kv in source.Source)
            {
                data[kv.Key.Replace(".", ":")] = kv.Value?.ToString();
            }
        }

        config.AddInMemoryCollection(data);
    }
}